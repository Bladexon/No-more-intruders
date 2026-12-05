using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Controla el estado de la partida: preparación, oleada en curso, victoria o derrota.
// Hay uno por escena. "Instance" es un acceso global sencillo (patrón singleton)
// para que invasores y defensas encuentren la energía y la salud sin buscarlas.
[RequireComponent(typeof(EnergyBank), typeof(BodyHealth))]
public class GameManager : MonoBehaviour
{
    public enum State { Building, WaveInProgress, Won, Lost }

    public static GameManager Instance { get; private set; }

    [Tooltip("Datos del nivel: energía inicial, salud del cuerpo y oleadas.")]
    [SerializeField] private LevelData level;

    [Tooltip("Generador de oleadas de esta escena.")]
    [SerializeField] private WaveSpawner spawner;

    public LevelData Level => level;
    public EnergyBank Energy { get; private set; }
    public BodyHealth Health { get; private set; }
    public State CurrentState { get; private set; } = State.Building;

    // Número de oleadas ya iniciadas (1 = la primera está en curso o ya terminó).
    public int WavesStarted { get; private set; }
    public int TotalWaves => level != null ? level.waves.Count : 0;

    public event Action<State> OnStateChanged;
    public event Action<int, int> OnWaveChanged; // (oleada actual, total)

    private void Awake()
    {
        Instance = this;
        Energy = GetComponent<EnergyBank>();
        Health = GetComponent<BodyHealth>();
        Time.timeScale = 1f; // por si venimos de una pantalla de fin que pausó el juego
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        if (level == null)
        {
            Debug.LogError("GameManager: falta asignar el LevelData en el Inspector.", this);
            return;
        }
        Energy.ResetTo(level.startingEnergy);
        Health.ResetTo(level.bodyHealth);
        Health.OnDepleted += HandleBodyDepleted;
        OnWaveChanged?.Invoke(WavesStarted, TotalWaves);
        SetState(State.Building);
    }

    private void Update()
    {
        // Una oleada termina cuando ya salieron todos sus invasores y no queda ninguno vivo.
        if (CurrentState != State.WaveInProgress) return;
        if (spawner.IsSpawning || Enemy.Active.Count > 0) return;

        if (WavesStarted >= TotalWaves) SetState(State.Won);
        else SetState(State.Building);
    }

    public bool CanStartNextWave => CurrentState == State.Building && WavesStarted < TotalWaves;

    // Lo llama el botón "Iniciar oleada".
    public void StartNextWave()
    {
        if (!CanStartNextWave) return;
        WaveData wave = level.waves[WavesStarted];
        WavesStarted++;
        OnWaveChanged?.Invoke(WavesStarted, TotalWaves);
        SetState(State.WaveInProgress);
        spawner.Spawn(wave);
    }

    // Lo llaman los botones de las pantallas de fin.
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        // Ojo: la escena debe estar en la lista de escenas del Build Profile para poder recargarse.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void HandleBodyDepleted()
    {
        if (CurrentState == State.Won || CurrentState == State.Lost) return;
        spawner.StopSpawning();
        SetState(State.Lost);
    }

    private void SetState(State newState)
    {
        CurrentState = newState;
        // Al terminar la partida pausamos el tiempo para que todo se detenga.
        if (newState == State.Won || newState == State.Lost) Time.timeScale = 0f;
        OnStateChanged?.Invoke(newState);
    }
}
