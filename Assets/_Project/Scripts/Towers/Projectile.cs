using UnityEngine;

// Proyectil teledirigido: persigue a su objetivo y le hace daño al alcanzarlo.
// No usa física; basta con medir la distancia cada cuadro.
public class Projectile : MonoBehaviour
{
    [Tooltip("Distancia a la que se considera que el proyectil impactó.")]
    [SerializeField] private float hitDistance = 0.1f;

    [Tooltip("Segundos máximos de vida, por seguridad.")]
    [SerializeField] private float maxLifetime = 5f;

    private Enemy target;
    private float damage;
    private float speed;

    public void Launch(Enemy target, float damage, float speed)
    {
        this.target = target;
        this.damage = damage;
        this.speed = speed;
        Destroy(gameObject, maxLifetime);
    }

    private void Update()
    {
        // Si el objetivo ya no existe, el proyectil desaparece.
        if (target == null || target.IsDead)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 targetPos = target.transform.position;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        if ((targetPos - transform.position).sqrMagnitude <= hitDistance * hitDistance)
        {
            target.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
