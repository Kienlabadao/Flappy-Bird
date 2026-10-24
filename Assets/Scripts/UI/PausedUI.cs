using UnityEngine;
using UnityEngine.UI;

public class PausedUI : MonoBehaviour {
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    private void Awake() {
        volumeSlider.onValueChanged.AddListener((value) => {
            SoundManager.Instance.ChangeVolume((int)value);
        });
        resumeButton.onClick.AddListener(() => {
            GameManager.Instance.TogglePauseGame();
        });
        restartButton.onClick.AddListener(() => {
            SoundManager.Instance.PlayScreenSwooshSound();

            SceneLoader.Load(SceneLoader.Scene.GameScene);
        });
        mainMenuButton.onClick.AddListener(() => {
            SceneLoader.Load(SceneLoader.Scene.MainMenuScene);
        });

        resumeButton.Select();
    }

    private void Start() {
        GameManager.Instance.OnGamePaused += GameManager_OnGamePaused;
        GameManager.Instance.OnGameUnpaused += GameManager_OnGameUnpaused;

        Hide();
    }

    private void OnDestroy() {
        GameManager.Instance.OnGamePaused -= GameManager_OnGamePaused;
        GameManager.Instance.OnGameUnpaused -= GameManager_OnGameUnpaused;
    }

    private void GameManager_OnGameUnpaused(object sender, System.EventArgs e) {
        Hide();
    }

    private void GameManager_OnGamePaused(object sender, System.EventArgs e) {
        Show();
    }

    public void Show() {
        volumeSlider.value = (float)SoundManager.Instance.GetVolume();

        gameObject.SetActive(true);
    }

    public void Hide() {
        gameObject.SetActive(false);
    }
}
