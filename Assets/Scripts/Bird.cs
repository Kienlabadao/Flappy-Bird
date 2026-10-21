using System;
using UnityEngine;

public class Bird : MonoBehaviour {
    public static Bird Instance { get; private set; }

    public event EventHandler OnBirdCrashed;
    public event EventHandler OnPipePassed;
    public event EventHandler OnBirdFlapped;

    [SerializeField] private float flyPower = 7f;
    [SerializeField] private float gravityScale = 2f;

    private Rigidbody2D rigidbody2D;

    private void Awake() {
        if (Instance != null) {
            Debug.LogError("There is more than one Bird instance!");
        }
        Instance = this;

        rigidbody2D = GetComponent<Rigidbody2D>();
        rigidbody2D.gravityScale = 0f;
    }

    private void Start() {
        GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;
        GameInput.Instance.OnFlyAction += GameInput_OnFlyAction;
    }

    private void OnDestroy() {
        GameManager.Instance.OnStateChanged -= GameManager_OnStateChanged;
        GameInput.Instance.OnFlyAction -= GameInput_OnFlyAction;
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (GameManager.Instance.IsGamePlaying()) {
            OnBirdCrashed?.Invoke(this, EventArgs.Empty);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.TryGetComponent(out Gap gap)) {
            OnPipePassed?.Invoke(this, EventArgs.Empty);
        }
    }

    private void GameInput_OnFlyAction(object sender, System.EventArgs e) {
        if (GameManager.Instance.IsWaitingToStart() || GameManager.Instance.IsGamePlaying()) {
            rigidbody2D.linearVelocity = Vector2.up * flyPower;

            OnBirdFlapped?.Invoke(this, EventArgs.Empty);
        }
    }

    private void GameManager_OnStateChanged(object sender, System.EventArgs e) {
        if (GameManager.Instance.IsGamePlaying()) {
            rigidbody2D.gravityScale = gravityScale;
        }
    }
}
