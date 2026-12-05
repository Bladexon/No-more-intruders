using System.Collections.Generic;
using UnityEngine;

// Un invasor en escena: guarda su vida y avisa al morir.
// El movimiento está en EnemyMovement (componentes pequeños, una responsabilidad cada uno).
[RequireComponent(typeof(EnemyMovement))]
public class Enemy : MonoBehaviour
{
    // Lista de todos los invasores vivos. Las defensas la recorren para buscar objetivos
    // y el GameManager la usa para saber si la oleada terminó.
    public static readonly List<Enemy> Active = new List<Enemy>();

    public EnemyData Data { get; private set; }
    public float Health { get; private set; }
    public bool IsDead => Health <= 0f;

    // Qué tanto ha avanzado por el camino. Sirve para atacar primero al más avanzado.
    public float Progress => movement.DistanceTravelled;

    private EnemyMovement movement;

    // Limpia la lista al entrar a Play (por si el editor no recarga los scripts entre pruebas).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Active.Clear();

    private void Awake() => movement = GetComponent<EnemyMovement>();

    private void OnEnable() => Active.Add(this);
    private void OnDisable() => Active.Remove(this);

    // El spawner lo llama justo después de crear el invasor.
    public void Init(EnemyData data, EnemyPath path)
    {
        Data = data;
        Health = data.maxHealth;
        movement.Init(path, data.speed);
        movement.OnReachedEnd += HandleReachedEnd;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;
        Health -= amount;
        if (IsDead)
        {
            GameManager.Instance.Energy.Add(Data.energyReward);
            Destroy(gameObject);
        }
    }

    private void HandleReachedEnd()
    {
        if (IsDead) return; // ya murió este mismo cuadro: no cuenta como llegada
        Health = 0f;
        GameManager.Instance.Health.TakeDamage(Data.damageToBody);
        Destroy(gameObject);
    }
}
