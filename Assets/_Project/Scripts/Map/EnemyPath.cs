using UnityEngine;

// Camino que siguen los invasores. Cada hijo de este objeto es un waypoint (punto de paso),
// en el orden en que aparecen en la jerarquía. El primero es la entrada y el último la salida.
// Para cambiar el camino basta con mover, agregar o reordenar hijos en la escena.
public class EnemyPath : MonoBehaviour
{
    public int Count => transform.childCount;

    public Vector3 GetPoint(int index) => transform.GetChild(index).position;

    // Dibuja el camino en la vista Scene (solo en el editor) para verlo mientras se edita.
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        for (int i = 0; i < transform.childCount; i++)
        {
            Vector3 p = transform.GetChild(i).position;
            Gizmos.DrawWireSphere(p, 0.2f);
            if (i > 0) Gizmos.DrawLine(transform.GetChild(i - 1).position, p);
        }
    }
}
