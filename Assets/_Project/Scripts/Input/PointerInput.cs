using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Lee los toques (o clics del mouse en el editor) con el Input System nuevo.
// "Pointer" agrupa mouse, pantalla táctil y lápiz, así que el mismo código sirve en PC y en Android.
// Si el toque cae sobre un botón de la interfaz, se ignora para no colocar defensas por debajo.
public class PointerInput : MonoBehaviour
{
    [SerializeField] private Camera worldCamera;
    [SerializeField] private TowerPlacer placer;

    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();

    private void Awake()
    {
        if (worldCamera == null) worldCamera = Camera.main;
    }

    private void Update()
    {
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame) return;

        Vector2 screenPos = pointer.position.ReadValue();
        if (IsOverUI(screenPos)) return;

        // Pantalla (píxeles) -> mundo. Con cámara ortográfica basta con fijar z en 0.
        Vector3 world = worldCamera.ScreenToWorldPoint(screenPos);
        world.z = 0f;
        placer.TryPlaceAt(world);
    }

    private bool IsOverUI(Vector2 screenPos)
    {
        if (EventSystem.current == null) return false;
        var data = new PointerEventData(EventSystem.current) { position = screenPos };
        uiHits.Clear();
        EventSystem.current.RaycastAll(data, uiHits);
        return uiHits.Count > 0;
    }
}
