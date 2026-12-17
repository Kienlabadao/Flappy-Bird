using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
[RequireComponent(typeof(Rigidbody2D))]
public partial class Bird : MonoBehaviour {
    public static Bird Instance { get; private set; }

    private const float FALL_ROTATION_ANGLE = -90f;

    private enum State {
        Fly,
        Crashed,
        Grounded,
    }

    public event EventHandler<OnBirdCrashedEventArgs> OnBirdCrashed;
    public class OnBirdCrashedEventArgs : EventArgs {
        public bool isCrashOnGround;
    }
    public event EventHandler OnPipePassed;
    public event EventHandler OnBirdFlapped;

    [SerializeField] private float flyPower = 7f;
    [SerializeField] private float gravityScale = 2f;
    [SerializeField] private float rotationSpeed = 4f;
    [SerializeField] private float fallRotationSpeed = 5f;

    private Rigidbody2D rigidbody2D;
    private State state = State.Fly;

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

    private void Update() {
        switch (state) {
            case State.Fly:
                transform.eulerAngles = new Vector3(0f, 0f, rigidbody2D.linearVelocityY * rotationSpeed);

                break;
            case State.Crashed:
                float fallAngle = Mathf.LerpAngle(transform.eulerAngles.z, FALL_ROTATION_ANGLE, Time.deltaTime * fallRotationSpeed);

                transform.eulerAngles = new Vector3(0f, 0f, fallAngle);
                // Stop the bird from bouncing off if crash at specific angle (corner)
                rigidbody2D.linearVelocity = new Vector2(0f, rigidbody2D.linearVelocityY);

                break;
            case State.Grounded:
                break;
            default:
                throw new NotImplementedException($"State {state} not implemented!");
        }
    }

    private void OnDestroy() {
        GameManager.Instance.OnStateChanged -= GameManager_OnStateChanged;
        GameInput.Instance.OnFlyAction -= GameInput_OnFlyAction;
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.TryGetComponent(out Ground ground)) {
            state = State.Grounded;
        }

        if (GameManager.Instance.IsGamePlaying()) {
            if (state == State.Fly && state != State.Grounded) {
                state = State.Crashed;
            }

            OnBirdCrashed?.Invoke(this, new OnBirdCrashedEventArgs {
                isCrashOnGround = state == State.Grounded,
            });
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.TryGetComponent(out Gap gap)) {
            OnPipePassed?.Invoke(this, EventArgs.Empty);
        }
    }

    private void GameInput_OnFlyAction(object sender, System.EventArgs e) {
        if (!GameManager.Instance.IsGamePaused() && (GameManager.Instance.IsWaitingToStart() || GameManager.Instance.IsGamePlaying())) {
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
