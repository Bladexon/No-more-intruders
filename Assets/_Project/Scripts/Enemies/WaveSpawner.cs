using System.Collections;
using UnityEngine;

// Crea los invasores de una oleada según su WaveData.
// Usa una corrutina: una función que puede "esperar" (yield) sin congelar el juego.
public class WaveSpawner : MonoBehaviour
{
    [Tooltip("Camino que seguirán los invasores. Salen en su primer waypoint.")]
    [SerializeField] private EnemyPath path;

    public bool IsSpawning { get; private set; }

    private Coroutine routine;

    public void Spawn(WaveData wave)
    {
        StopSpawning();
        routine = StartCoroutine(SpawnRoutine(wave));
    }

    public void StopSpawning()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        IsSpawning = false;
    }

    private IEnumerator SpawnRoutine(WaveData wave)
    {
        IsSpawning = true;
        foreach (WaveData.EnemyGroup group in wave.groups)
        {
            if (group.delayBefore > 0f) yield return new WaitForSeconds(group.delayBefore);
            for (int i = 0; i < group.count; i++)
            {
                SpawnEnemy(group.enemy);
                if (i < group.count - 1) yield return new WaitForSeconds(group.spawnInterval);
            }
        }
        IsSpawning = false;
        routine = null;
    }

    private void SpawnEnemy(EnemyData data)
    {
        if (data == null || data.prefab == null)
        {
            Debug.LogWarning("WaveSpawner: un grupo no tiene EnemyData o su prefab.", this);
            return;
        }
        GameObject go = Instantiate(data.prefab, path.GetPoint(0), Quaternion.identity);
        go.GetComponent<Enemy>().Init(data, path);
    }
}
