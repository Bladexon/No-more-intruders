using UnityEngine;

// Datos de un tipo de invasor (patógeno).
// Es un ScriptableObject: un archivo de datos que vive en el proyecto (.asset)
// y que el equipo puede editar en el Inspector sin tocar código.
// Varios invasores en escena pueden compartir el mismo EnemyData.
[CreateAssetMenu(fileName = "NuevoInvasor", menuName = "No More Intruders/Datos de invasor")]
public class EnemyData : ScriptableObject
{
    [Header("Identidad")]
    [Tooltip("Nombre que se muestra en el juego, por ejemplo Streptococcus pneumoniae.")]
    public string displayName = "Invasor";

    [Tooltip("Prefab con el sprite o la animación del invasor. El spawner lo instancia.")]
    public GameObject prefab;

    [Header("Estadísticas (valores provisionales)")]
    [Tooltip("Vida máxima. Al llegar a 0 el invasor muere.")]
    [Min(1)] public float maxHealth = 10f;

    [Tooltip("Velocidad de avance por el camino, en unidades por segundo (1 unidad = 1 casilla).")]
    [Min(0.1f)] public float speed = 1.5f;

    [Tooltip("Salud que le quita al cuerpo si llega al final del camino.")]
    [Min(0)] public int damageToBody = 1;

    [Tooltip("Energía que recibe el jugador al eliminarlo.")]
    [Min(0)] public int energyReward = 5;
}
