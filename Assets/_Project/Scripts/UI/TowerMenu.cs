using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Menú de defensas: crea un botón por cada TowerData de la lista
// y el botón para iniciar la siguiente oleada.
public class TowerMenu : MonoBehaviour
{
    [Tooltip("Defensas disponibles en este nivel, en el orden en que aparecen.")]
    [SerializeField] private List<TowerData> towers = new List<TowerData>();

    [SerializeField] private TowerPlacer placer;

    [Tooltip("Botón de ejemplo (desactivado). Se copia una vez por defensa.")]
    [SerializeField] private Button buttonTemplate;

    [SerializeField] private Button startWaveButton;

    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = new Color(1f, 0.85f, 0.3f);
    [SerializeField] private Color unaffordableColor = new Color(0.5f, 0.5f, 0.5f);

    private readonly Dictionary<TowerData, Button> buttons = new Dictionary<TowerData, Button>();

    private void Start()
    {
        buttonTemplate.gameObject.SetActive(false);
        foreach (TowerData data in towers)
        {
            if (data == null) continue; // casilla vacía en la lista del Inspector
            Button b = Instantiate(buttonTemplate, buttonTemplate.transform.parent);
            b.gameObject.SetActive(true);
            // Si el botón tiene un hijo "Icono", el dibujo va ahí y el texto solo muestra el costo.
            Transform iconChild = b.transform.Find("Icono");
            Text label = b.GetComponentInChildren<Text>();
            if (iconChild != null && data.icon != null)
            {
                iconChild.GetComponent<Image>().sprite = data.icon;
                label.text = data.cost.ToString();
            }
            else
            {
                label.text = $"{data.displayName}\n{data.cost}";
                if (data.icon != null) b.image.sprite = data.icon;
            }
            TowerData captured = data; // copia local para que cada botón recuerde su defensa
            b.onClick.AddListener(() => placer.Select(captured));
            buttons[data] = b;
        }

        startWaveButton.onClick.AddListener(() => GameManager.Instance.StartNextWave());
        placer.OnSelectionChanged += _ => Refresh();
        GameManager.Instance.Energy.OnChanged += _ => Refresh();
        GameManager.Instance.OnStateChanged += _ => Refresh();
        Refresh();
    }

    private void Refresh()
    {
        GameManager gm = GameManager.Instance;
        foreach (var pair in buttons)
        {
            Color c = pair.Key == placer.Selected ? selectedColor
                : gm.Energy.CanAfford(pair.Key.cost) ? normalColor
                : unaffordableColor;
            pair.Value.image.color = c;
        }
        startWaveButton.interactable = gm.CanStartNextWave;
    }
}
