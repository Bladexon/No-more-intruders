using UnityEngine;

// Una defensa colocada: busca al invasor más avanzado dentro de su rango y le dispara.
public class Tower : MonoBehaviour
{
    // Cómo voltea la defensa hacia su objetivo.
    public enum AimMode
    {
        None,   // no se mueve
        Flip,   // espejo izquierda/derecha (para dibujos vistos de frente)
        Rotate, // gira completa hacia el objetivo (para dibujos vistos desde arriba)
    }

    [Tooltip("Punto desde donde salen los proyectiles. Si está vacío, se usa el centro de la defensa.")]
    [SerializeField] private Transform firePoint;

    [Header("Apuntar")]
    [SerializeField] private AimMode aimMode = AimMode.Flip;

    [Tooltip("Parte que gira o se voltea. Si está vacío, se usa este mismo objeto.")]
    [SerializeField] private Transform visual;

    [Tooltip("Solo para Flip: márcalo si el dibujo original mira hacia la izquierda.")]
    [SerializeField] private bool spriteFacesLeft = false;

    [Tooltip("Solo para Rotate: hacia dónde apunta el dibujo original. 0 = derecha, 90 = arriba.")]
    [SerializeField] private float spriteForwardAngle = 90f;

    [Tooltip("Solo para Rotate: grados por segundo. 0 = gira al instante.")]
    [SerializeField] private float turnSpeed = 720f;

    private SpriteRenderer visualRenderer;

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

    private void Awake()
    {
        if (visual == null) visual = transform;
        visualRenderer = visual.GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        if (Data == null) return;

        cooldown -= Time.deltaTime;

        // Si el objetivo murió o salió del rango, buscamos otro.
        if (!IsValidTarget(target)) target = FindTarget();
        if (target == null) return;

        Aim(target.transform.position);
        if (cooldown > 0f) return;

        Shoot(target);
        cooldown = 1f / Data.fireRate;
    }

    private void Aim(Vector3 targetPos)
    {
        Vector3 dir = targetPos - transform.position;
        switch (aimMode)
        {
            case AimMode.Flip:
                if (visualRenderer != null && Mathf.Abs(dir.x) > 0.01f)
                {
                    bool targetIsLeft = dir.x < 0f;
                    visualRenderer.flipX = targetIsLeft != spriteFacesLeft;
                }
                break;

            case AimMode.Rotate:
                // Atan2 da el ángulo de la dirección; le restamos hacia dónde mira el dibujo.
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - spriteForwardAngle;
                Quaternion goal = Quaternion.Euler(0f, 0f, angle);
                visual.rotation = turnSpeed <= 0f
                    ? goal
                    : Quaternion.RotateTowards(visual.rotation, goal, turnSpeed * Time.deltaTime);
                break;
        }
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
