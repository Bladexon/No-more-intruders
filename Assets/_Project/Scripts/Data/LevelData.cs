using System.Collections.Generic;
using UnityEngine;

// Configuración de un nivel: recursos iniciales y la lista de oleadas.
// Así cada nivel nuevo es otro archivo de datos, sin cambiar código.
[CreateAssetMenu(fileName = "NuevoNivel", menuName = "No More Intruders/Datos de nivel")]
public class LevelData : ScriptableObject
{
    [Tooltip("Nombre del nivel, por ejemplo Vaso sanguíneo.")]
    public string displayName = "Nivel";

    [Header("Valores iniciales (provisionales)")]
    [Tooltip("Energía con la que empieza el jugador.")]
    [Min(0)] public int startingEnergy = 100;

    [Tooltip("Salud inicial del cuerpo. Si llega a 0, se pierde el nivel.")]
    [Min(1)] public int bodyHealth = 20;

    [Header("Oleadas")]
    [Tooltip("Oleadas del nivel, en orden. Ganas al sobrevivir a la última.")]
    public List<WaveData> waves = new List<WaveData>();
}
