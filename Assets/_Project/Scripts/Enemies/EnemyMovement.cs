using System;
using UnityEngine;

// Mueve al invasor de waypoint en waypoint a velocidad constante.
public class EnemyMovement : MonoBehaviour
{
    public float DistanceTravelled { get; private set; }
    public event Action OnReachedEnd;

    private EnemyPath path;
    private float speed;
    private int targetIndex;

    public void Init(EnemyPath path, float speed)
    {
        this.path = path;
        this.speed = speed;
        transform.position = path.GetPoint(0);
        targetIndex = 1;
    }

    private void Update()
    {
        if (path == null || targetIndex >= path.Count) return;

        // Distancia que toca recorrer este cuadro. Time.deltaTime hace que la velocidad
        // no dependa de los FPS y que el juego se detenga cuando Time.timeScale = 0.
        float step = speed * Time.deltaTime;

        // Un bucle por si en un cuadro alcanza a pasar más de un waypoint (velocidad alta).
        while (step > 0f && targetIndex < path.Count)
        {
            Vector3 target = path.GetPoint(targetIndex);
            float distance = Vector3.Distance(transform.position, target);
            if (step < distance)
            {
                transform.position = Vector3.MoveTowards(transform.position, target, step);
                DistanceTravelled += step;
                step = 0f;
            }
            else
            {
                transform.position = target;
                DistanceTravelled += distance;
                step -= distance;
                targetIndex++;
            }
        }

        if (targetIndex >= path.Count) OnReachedEnd?.Invoke();
    }
}
