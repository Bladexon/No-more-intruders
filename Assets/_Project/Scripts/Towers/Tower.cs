using UnityEngine;

// Una defensa colocada: busca al invasor más avanzado dentro de su rango y le dispara.
public class Tower : MonoBehaviour
{
    [Tooltip("Punto desde donde salen los proyectiles. Si está vacío, se usa el centro de la defensa.")]
    [SerializeField] private Transform firePoint;

    public TowerData Data { get; private set; }
    public Vector3Int Cell { get; private set; }

    private float cooldown;
    private Enemy target;

    // TowerPlacer lo llama justo después de crear la defensa.
    public void Init(TowerData data, Vector3Int cell)
    {
        Data = data;
        Cell = cell;
    }

    private void Update()
    {
        if (Data == null) return;

        cooldown -= Time.deltaTime;

        // Si el objetivo murió o salió del rango, buscamos otro.
        if (!IsValidTarget(target)) target = FindTarget();
        if (target == null || cooldown > 0f) return;

        Shoot(target);
        cooldown = 1f / Data.fireRate;
    }

    private bool IsValidTarget(Enemy e)
    {
        if (e == null || e.IsDead) return false;
        return (e.transform.position - transform.position).sqrMagnitude <= Data.range * Data.range;
    }

    // Criterio "el primero": de los que están en rango, el que más ha avanzado por el camino.
    private Enemy FindTarget()
    {
        Enemy best = null;
        foreach (Enemy e in Enemy.Active)
        {
            if (!IsValidTarget(e)) continue;
            if (best == null || e.Progress > best.Progress) best = e;
        }
        return best;
    }

    private void Shoot(Enemy enemy)
    {
        if (Data.projectilePrefab == null)
        {
            // Sin proyectil configurado, el daño es instantáneo.
            enemy.TakeDamage(Data.damage);
            return;
        }
        Vector3 origin = firePoint != null ? firePoint.position : transform.position;
        GameObject go = Instantiate(Data.projectilePrefab, origin, Quaternion.identity);
        go.GetComponent<Projectile>().Launch(enemy, Data.damage, Data.projectileSpeed);
    }

    // Muestra el rango en la vista Scene al seleccionar la defensa.
    private void OnDrawGizmosSelected()
    {
        if (Data == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, Data.range);
    }
}
