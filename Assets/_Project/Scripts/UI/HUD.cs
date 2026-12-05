using UnityEngine;
using UnityEngine.UI;

// Muestra energía, salud del cuerpo y número de oleada.
// Se suscribe a los eventos del juego: solo actualiza el texto cuando algo cambia.
public class HUD : MonoBehaviour
{
    [SerializeField] private Text energyText;
    [SerializeField] private Text healthText;
    [SerializeField] private Text waveText;

    private GameManager gm;

    // Start en vez de Awake: así el GameManager ya existe (su Awake corre antes que cualquier Start).
    private void Start()
    {
        gm = GameManager.Instance;
        gm.Energy.OnChanged += UpdateEnergy;
        gm.Health.OnChanged += UpdateHealth;
        gm.OnWaveChanged += UpdateWave;

        // Valores iniciales, por si los eventos ya se dispararon antes de suscribirnos.
        UpdateEnergy(gm.Energy.Current);
        UpdateHealth(gm.Health.Current, gm.Health.Max);
        UpdateWave(gm.WavesStarted, gm.TotalWaves);
    }

    // Siempre hay que desuscribirse: si no, el evento apuntaría a un objeto destruido.
    private void OnDestroy()
    {
        if (gm == null) return;
        gm.Energy.OnChanged -= UpdateEnergy;
        gm.Health.OnChanged -= UpdateHealth;
        gm.OnWaveChanged -= UpdateWave;
    }

    private void UpdateEnergy(int value) => energyText.text = $"Energía: {value}";
    private void UpdateHealth(int current, int max) => healthText.text = $"Salud: {current}/{max}";
    private void UpdateWave(int current, int total) => waveText.text = $"Oleada: {current}/{total}";
}
