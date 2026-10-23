using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI bestScoreText;
    [SerializeField] private Image medalImage;
    [SerializeField] private List<MedalSO> medalSOList;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    private void Awake() {
        medalSOList.Sort((medalSO1, medalSO2) => medalSO1.minScore.CompareTo((medalSO2.minScore)));

        restartButton.onClick.AddListener(() => {
            SoundManager.Instance.PlayScreenSwooshSound();

            SceneLoader.Load(SceneLoader.Scene.GameScene);
        });
        mainMenuButton.onClick.AddListener(() => {
            SceneLoader.Load(SceneLoader.Scene.MainMenuScene);
        });
    }

    private void Start() {
        GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;

        Hide();
    }

    private void OnDestroy() {
        GameManager.Instance.OnStateChanged -= GameManager_OnStateChanged;
    }

    private void GameManager_OnStateChanged(object sender, System.EventArgs e) {
        if (GameManager.Instance.IsGameOver()) {
            Show();
        } else {
            Hide();
        }
    }

    private void UpdateVisual() {
        int score = GameManager.Instance.GetScore();
        int bestScore = GameManager.Instance.GetPreviousBestScore();
        if (bestScore < score) {
            bestScore = score;
        }
        MedalSO currentMedalSO = null;
        foreach (MedalSO medalSO in medalSOList) {
            if (score >= medalSO.minScore) {
                currentMedalSO = medalSO;
            } else {
                break;
            }
        }

        scoreText.text = score.ToString();
        bestScoreText.text = bestScore.ToString();
        if (currentMedalSO != null) {
            medalImage.sprite = currentMedalSO.sprite;
            medalImage.enabled = true;
        } else {
            medalImage.enabled = false;
        }
    }

    private void Show() {
        gameObject.SetActive(true);
        UpdateVisual();
    }

    private void Hide() {
        gameObject.SetActive(false);
    }
}
