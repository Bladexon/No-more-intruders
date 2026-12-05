using System;
using UnityEngine;

// Energía: la moneda del juego. Se gasta al colocar defensas y se gana al eliminar invasores.
// El evento OnChanged avisa a quien le interese (por ejemplo el HUD) sin que este script los conozca.
public class EnergyBank : MonoBehaviour
{
    public int Current { get; private set; }

    // Se dispara cada vez que cambia la energía, con el valor nuevo.
    public event Action<int> OnChanged;

    public void ResetTo(int amount)
    {
        Current = Mathf.Max(0, amount);
        OnChanged?.Invoke(Current);
    }

    public bool CanAfford(int cost) => Current >= cost;

    // Intenta pagar. Devuelve false (y no cobra nada) si no alcanza.
    public bool TrySpend(int cost)
    {
        if (!CanAfford(cost)) return false;
        Current -= cost;
        OnChanged?.Invoke(Current);
        return true;
    }

    public void Add(int amount)
    {
        if (amount <= 0) return;
        Current += amount;
        OnChanged?.Invoke(Current);
    }
}
