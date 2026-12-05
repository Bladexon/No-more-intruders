using UnityEngine;
using UnityEngine.UI;

// Pantalla de victoria o derrota. Aparece cuando el GameManager cambia a Won o Lost.
public class EndScreen : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Text titleText;
    [SerializeField] private Text messageText;
    [SerializeField] private Button retryButton;

    [SerializeField] private string winTitle = "¡Victoria!";
    [TextArea] [SerializeField] private string winMessage = "El sistema inmune detuvo a todos los invasores.";
    [SerializeField] private string loseTitle = "Derrota";
    [TextArea] [SerializeField] private string loseMessage = "Los invasores superaron las defensas del cuerpo.";

    private void Awake()
    {
        panel.SetActive(false);
        retryButton.onClick.AddListener(() => GameManager.Instance.RestartLevel());
    }

    private void Start() => GameManager.Instance.OnStateChanged += HandleState;

    private void OnDestroy()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnStateChanged -= HandleState;
    }

    private void HandleState(GameManager.State state)
    {
        if (state == GameManager.State.Won) Show(winTitle, winMessage);
        else if (state == GameManager.State.Lost) Show(loseTitle, loseMessage);
    }

    private void Show(string title, string message)
    {
        titleText.text = title;
        messageText.text = message;
        panel.SetActive(true);
    }
}
