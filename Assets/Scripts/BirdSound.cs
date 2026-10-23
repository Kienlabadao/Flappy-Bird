using UnityEngine;

public class BirdSound : MonoBehaviour {
    [SerializeField] private Bird bird;

    private void Start() {
        bird.OnPipePassed += Bird_OnPipePassed;
        bird.OnBirdCrashed += Bird_OnBirdCrashed;
        bird.OnBirdFlapped += Bird_OnBirdFlapped;
    }

    private void OnDestroy() {
        bird.OnPipePassed -= Bird_OnPipePassed;
        bird.OnBirdCrashed -= Bird_OnBirdCrashed;
        bird.OnBirdFlapped -= Bird_OnBirdFlapped;
    }

    private void Bird_OnBirdFlapped(object sender, System.EventArgs e) {
        SoundManager.Instance.PlayBirdFlapSound();
    }

    private void Bird_OnBirdCrashed(object sender, System.EventArgs e) {
        SoundManager.Instance.PlayBirdCrashSound();
    }

    private void Bird_OnPipePassed(object sender, System.EventArgs e) {
        SoundManager.Instance.PlayScoreSound();
    }
}
