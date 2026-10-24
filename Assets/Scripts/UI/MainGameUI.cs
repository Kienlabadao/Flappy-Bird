using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainGameUI : MonoBehaviour {
    [SerializeField] private Button menuButton;
    [SerializeField] private TextMeshProUGUI scoreText;

    private void Awake() {
        menuButton.onClick.AddListener(() => {
            GameManager.Instance.TogglePauseGame();
        });
    }

    private void Start() {
        GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;
        GameManager.Instance.OnScoreUpdated += GameManager_OnScoreUpdated;

        Show();
    }

    private void OnDestroy() {
        GameManager.Instance.OnScoreUpdated -= GameManager_OnScoreUpdated;
        GameManager.Instance.OnStateChanged -= GameManager_OnStateChanged;
    }

    private void GameManager_OnStateChanged(object sender, System.EventArgs e) {
        if (GameManager.Instance.IsWaitingToStart() || GameManager.Instance.IsGamePlaying()) {
            Show();
        } else {
            Hide();
        }
    }

    private void GameManager_OnScoreUpdated(object sender, System.EventArgs e) {
        UpdateScoreText();
    }

    private void UpdateScoreText() {
        scoreText.text = GameManager.Instance.GetScore().ToString();
    }

    public void Show() {
        gameObject.SetActive(true);

        UpdateScoreText();
    }

    public void Hide() {
        gameObject.SetActive(false);
    }
}
