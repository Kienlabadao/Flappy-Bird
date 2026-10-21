using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI scoreText;

    private void Start() {
        GameManager.Instance.OnScoreUpdated += GameManager_OnScoreUpdated;

        UpdateScoreText();
    }

    private void OnDestroy() {
        GameManager.Instance.OnScoreUpdated -= GameManager_OnScoreUpdated;
    }

    private void GameManager_OnScoreUpdated(object sender, System.EventArgs e) {
        UpdateScoreText();
    }

    private void UpdateScoreText() {
        scoreText.text = GameManager.Instance.GetScore().ToString();
    }
}
