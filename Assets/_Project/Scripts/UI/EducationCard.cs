using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Tarjeta educativa: la primera vez que se coloca cada defensa, pausa el juego
// y muestra qué hace esa célula o mecanismo en el cuerpo real.
public class EducationCard : MonoBehaviour
{
    [Tooltip("Panel completo de la tarjeta (se activa y desactiva).")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Text titleText;
    [SerializeField] private Text bodyText;
    [SerializeField] private Image image;
    [SerializeField] private Button closeButton;

    // Defensas cuya tarjeta ya se vio. "static" hace que se recuerde aunque se reinicie el nivel,
    // mientras la app siga abierta. Si se quiere recordar entre sesiones, se puede guardar con PlayerPrefs.
    private static readonly HashSet<TowerData> seen = new HashSet<TowerData>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => seen.Clear();

    public bool IsOpen => panel.activeSelf;

    private float previousTimeScale = 1f;

    private void Awake()
    {
        panel.SetActive(false);
        closeButton.onClick.AddListener(Close);
    }

    public void ShowIfFirstTime(TowerData data)
    {
        if (!seen.Add(data)) return; // Add devuelve false si ya estaba
        titleText.text = data.cardTitle;
        bodyText.text = data.cardText;
        if (image != null)
        {
            image.sprite = data.cardImage;
            image.gameObject.SetActive(data.cardImage != null);
        }
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f; // pausa mientras se lee
        panel.SetActive(true);
    }

    private void Close()
    {
        panel.SetActive(false);
        Time.timeScale = previousTimeScale;
    }
}
