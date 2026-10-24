using System;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour {
    private enum State {
        Inactive,
        Animation,
        Active,
    }

    [SerializeField] private GameOverStatsCardUI statsCardUI;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private float animationTimerMax = .7f;

    private State state;
    private float animationTimer;


    private void Awake() {
        restartButton.onClick.AddListener(() => {
            SoundManager.Instance.PlayScreenSwooshSound();

            SceneLoader.Load(SceneLoader.Scene.GameScene);
        });
        mainMenuButton.onClick.AddListener(() => {
            SceneLoader.Load(SceneLoader.Scene.MainMenuScene);
        });

        restartButton.Select();
    }

    private void Start() {
        GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;

        Hide();
    }

    private void Update() {
        switch (state) {
            case State.Inactive:
                break;
            case State.Animation:
                animationTimer -= Time.deltaTime;
                if (animationTimer <= 0f) {
                    state = State.Active;

                    statsCardUI.Show(() => SetDisplayButton(true));
                }

                break;
            case State.Active:
                break;
            default:
                throw new NotImplementedException($"State {state} not implemented!");
        }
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

    private void SetDisplayButton(bool display) {
        restartButton.gameObject.SetActive(display);
        mainMenuButton.gameObject.SetActive(display);
    }

    public void Show() {
        gameObject.SetActive(true);

        animationTimer = animationTimerMax;
        state = State.Animation;

        SoundManager.Instance.PlayScreenSwooshSound();
    }

    public void Hide() {
        statsCardUI.Hide();
        SetDisplayButton(false);
        gameObject.SetActive(false);

        state = State.Inactive;
    }
}
