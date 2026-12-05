using System;
using UnityEngine;

// Coloca la defensa elegida en una casilla: revisa que esté libre, cobra la energía,
// crea la defensa y avisa para mostrar la tarjeta educativa la primera vez.
public class TowerPlacer : MonoBehaviour
{
    [SerializeField] private GridPlacement grid;
    [Tooltip("Objeto padre donde se agrupan las defensas en la jerarquía (opcional).")]
    [SerializeField] private Transform towersParent;
    [SerializeField] private EducationCard educationCard;

    public TowerData Selected { get; private set; }
    public event Action<TowerData> OnSelectionChanged;

    public void Select(TowerData data)
    {
        // Tocar la defensa que ya está elegida la deselecciona.
        Selected = Selected == data ? null : data;
        OnSelectionChanged?.Invoke(Selected);
    }

    // Lo llama PointerInput cuando el jugador toca el mapa.
    public void TryPlaceAt(Vector3 worldPos)
    {
        GameManager gm = GameManager.Instance;
        if (Selected == null || gm == null) return;
        if (gm.CurrentState == GameManager.State.Won || gm.CurrentState == GameManager.State.Lost) return;
        if (educationCard != null && educationCard.IsOpen) return;

        Vector3Int cell = grid.WorldToCell(worldPos);
        if (!grid.IsBuildable(cell)) return;
        if (!gm.Energy.TrySpend(Selected.cost)) return; // no alcanza la energía

        GameObject go = Instantiate(Selected.prefab, grid.CellCenter(cell), Quaternion.identity, towersParent);
        go.GetComponent<Tower>().Init(Selected, cell);
        grid.Occupy(cell, go);

        if (educationCard != null) educationCard.ShowIfFirstTime(Selected);
    }
}
