using System;
using UnityEngine;

public class GameManager : MonoBehaviour {
    public static GameManager Instance { get; private set; }

    private enum State {
        WaitingToStart,
        GamePlaying,
        GameOver,
    }

    public event EventHandler OnStateChanged;

    private State state;
    private int pipesPassed;

    private void Awake() {
        if (Instance != null) {
            Debug.LogError("There is more than one GameManager instance!");
        }
        Instance = this;

        state = State.WaitingToStart;
    }

    private void Start() {
        GameInput.Instance.OnFlyAction += GameInput_OnFlyAction;
        Bird.Instance.OnBirdCrashed += Bird_OnBirdCrashed;
        Bird.Instance.OnPipePassed += Bird_OnPipePassed;
    }

    private void Update() {
        switch (state) {
            case State.WaitingToStart:
                break;
            case State.GamePlaying:
                break;
            case State.GameOver:
                break;
            default:
                throw new NotImplementedException($"State {state} not implemented!");
        }
    }

    private void OnDestroy() {
        GameInput.Instance.OnFlyAction -= GameInput_OnFlyAction;
        Bird.Instance.OnBirdCrashed -= Bird_OnBirdCrashed;
        Bird.Instance.OnPipePassed -= Bird_OnPipePassed;
    }

    private void Bird_OnPipePassed(object sender, EventArgs e) {
        pipesPassed++;
    }

    private void Bird_OnBirdCrashed(object sender, EventArgs e) {
        if (state == State.GamePlaying) {
            ChangeState(State.GameOver);
        }
    }

    private void GameInput_OnFlyAction(object sender, EventArgs e) {
        if (state == State.WaitingToStart) {
            ChangeState(State.GamePlaying);
        }
    }

    private void ChangeState(State state) {
        this.state = state;

        OnStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public bool IsGamePlaying() {
        return state == State.GamePlaying;
    }

    public bool IsGameOver() {
        return state == State.GameOver;
    }
}
