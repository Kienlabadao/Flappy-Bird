using UnityEngine;

[RequireComponent(typeof(Animator))]
public class BirdVisual : MonoBehaviour {
    private const string CRASH = "Crash";

    [SerializeField] private Bird bird;

    private Animator animator;

    private void Awake() {
        animator = GetComponent<Animator>();
    }

    private void Start() {
        bird.OnBirdCrashed += Bird_OnBirdCrashed;
    }

    private void OnDestroy() {
        bird.OnBirdCrashed -= Bird_OnBirdCrashed;
    }

    private void Bird_OnBirdCrashed(object sender, System.EventArgs e) {
        animator.SetTrigger(CRASH);
    }
}
