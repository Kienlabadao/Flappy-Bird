using UnityEngine;

public class BirdSound : MonoBehaviour {
    [SerializeField] private Bird bird;
    [SerializeField] private float startPlayingFallSoundTimerMax = .3f;

    private float startPlayingFallSoundTimer;
    private bool playFallSound;

    private void Awake() {
        playFallSound = false;
    }

    private void Start() {
        bird.OnPipePassed += Bird_OnPipePassed;
        bird.OnBirdCrashed += Bird_OnBirdCrashed;
        bird.OnBirdFlapped += Bird_OnBirdFlapped;
    }

    private void Update() {
        if (playFallSound) {
            startPlayingFallSoundTimer -= Time.deltaTime;

            if (startPlayingFallSoundTimer <= 0f) {
                playFallSound = false;

                SoundManager.Instance.PlayBirdFallSound();
            }
        }
    }

    private void OnDestroy() {
        bird.OnPipePassed -= Bird_OnPipePassed;
        bird.OnBirdCrashed -= Bird_OnBirdCrashed;
        bird.OnBirdFlapped -= Bird_OnBirdFlapped;
    }

    private void Bird_OnBirdFlapped(object sender, System.EventArgs e) {
        SoundManager.Instance.PlayBirdFlapSound();
    }

    private void Bird_OnBirdCrashed(object sender, Bird.OnBirdCrashedEventArgs e) {
        SoundManager.Instance.PlayBirdCrashSound();

        if (!e.isCrashOnGround) {
            playFallSound = true;
            startPlayingFallSoundTimer = startPlayingFallSoundTimerMax;
        }
    }

    private void Bird_OnPipePassed(object sender, System.EventArgs e) {
        SoundManager.Instance.PlayScoreSound();
    }
}
