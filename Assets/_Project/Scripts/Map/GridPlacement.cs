using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

// Sabe qué casillas de la cuadrícula admiten una defensa.
// Regla: se puede construir donde hay tile en el Tilemap "construible" y no hay tile de camino,
// siempre que la casilla no esté ya ocupada por otra defensa.
public class GridPlacement : MonoBehaviour
{
    [Tooltip("Tilemap con las casillas donde se permite construir (el tejido alrededor del camino).")]
    [SerializeField] private Tilemap buildableTilemap;

    [Tooltip("Tilemap del camino. Sus casillas nunca son construibles.")]
    [SerializeField] private Tilemap pathTilemap;

    // Casillas ocupadas y la defensa que hay en cada una.
    private readonly Dictionary<Vector3Int, GameObject> occupied = new Dictionary<Vector3Int, GameObject>();

    // Convierte una posición del mundo en la celda de la cuadrícula que la contiene.
    public Vector3Int WorldToCell(Vector3 worldPos) => buildableTilemap.WorldToCell(worldPos);

    // Centro de la celda en coordenadas del mundo (donde se coloca la defensa).
    public Vector3 CellCenter(Vector3Int cell) => buildableTilemap.GetCellCenterWorld(cell);

    public bool IsBuildable(Vector3Int cell)
    {
        if (!buildableTilemap.HasTile(cell)) return false;
        if (pathTilemap != null && pathTilemap.HasTile(cell)) return false;
        return !occupied.ContainsKey(cell);
    }

    public void Occupy(Vector3Int cell, GameObject tower) => occupied[cell] = tower;

    // Para cuando se implemente vender defensas.
    public void Free(Vector3Int cell) => occupied.Remove(cell);
}
