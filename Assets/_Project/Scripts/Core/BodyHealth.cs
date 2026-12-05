using System;
using UnityEngine;

// Salud del cuerpo. Cada invasor que llega al final del camino le quita salud.
// Al llegar a cero se dispara OnDepleted y el GameManager declara la derrota.
public class BodyHealth : MonoBehaviour
{
    public int Current { get; private set; }
    public int Max { get; private set; }

    public event Action<int, int> OnChanged; // (actual, máxima)
    public event Action OnDepleted;

    public void ResetTo(int max)
    {
        Max = Mathf.Max(1, max);
        Current = Max;
        OnChanged?.Invoke(Current, Max);
    }

    public void TakeDamage(int amount)
    {
        if (Current <= 0 || amount <= 0) return;
        Current = Mathf.Max(0, Current - amount);
        OnChanged?.Invoke(Current, Max);
        if (Current == 0) OnDepleted?.Invoke();
    }
}
