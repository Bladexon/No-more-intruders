using UnityEngine;

// Datos de un tipo de defensa (célula o mecanismo del sistema inmune).
// Los nombres reales los define el equipo: aquí solo hay campos genéricos.
[CreateAssetMenu(fileName = "NuevaDefensa", menuName = "No More Intruders/Datos de defensa")]
public class TowerData : ScriptableObject
{
    [Header("Identidad")]
    [Tooltip("Nombre que se muestra en el menú de defensas.")]
    public string displayName = "Defensa";

    [Tooltip("Ícono para el botón del menú.")]
    public Sprite icon;

    [Tooltip("Prefab de la defensa que se coloca en la casilla.")]
    public GameObject prefab;

    [Header("Estadísticas (valores provisionales)")]
    [Tooltip("Energía que cuesta colocarla.")]
    [Min(0)] public int cost = 20;

    [Tooltip("Rango de ataque, en casillas.")]
    [Min(0.5f)] public float range = 2.5f;

    [Tooltip("Disparos por segundo.")]
    [Min(0.1f)] public float fireRate = 1f;

    [Tooltip("Daño de cada proyectil.")]
    [Min(0)] public float damage = 3f;

    [Tooltip("Prefab del proyectil que dispara.")]
    public GameObject projectilePrefab;

    [Tooltip("Velocidad del proyectil, en casillas por segundo.")]
    [Min(0.1f)] public float projectileSpeed = 8f;

    [Header("Tarjeta educativa")]
    [Tooltip("Título de la tarjeta que aparece la primera vez que se coloca esta defensa.")]
    public string cardTitle = "Título";

    [Tooltip("Texto breve que explica la función real de esta célula o mecanismo en el cuerpo.")]
    [TextArea(3, 8)] public string cardText = "Explicación de su función en el cuerpo humano.";

    [Tooltip("Imagen opcional para la tarjeta.")]
    public Sprite cardImage;
}
