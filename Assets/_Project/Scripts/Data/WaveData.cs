using System.Collections.Generic;
using UnityEngine;

// Una oleada: lista de grupos que salen uno tras otro.
// Ejemplo: 5 estreptococos cada 0.8 s, luego 2 priones cada 1.5 s.
[CreateAssetMenu(fileName = "NuevaOleada", menuName = "No More Intruders/Datos de oleada")]
public class WaveData : ScriptableObject
{
    // [System.Serializable] permite que esta clase simple se vea y edite en el Inspector.
    [System.Serializable]
    public class EnemyGroup
    {
        [Tooltip("Tipo de invasor de este grupo.")]
        public EnemyData enemy;

        [Tooltip("Cuántos invasores salen en este grupo.")]
        [Min(1)] public int count = 5;

        [Tooltip("Segundos entre un invasor y el siguiente.")]
        [Min(0.05f)] public float spawnInterval = 1f;

        [Tooltip("Segundos de espera antes de empezar este grupo.")]
        [Min(0)] public float delayBefore = 0f;
    }

    [Tooltip("Grupos de la oleada, en orden.")]
    public List<EnemyGroup> groups = new List<EnemyGroup>();
}
