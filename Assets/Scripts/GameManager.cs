using System;
using UnityEngine;

public class GameManager : MonoBehaviour {
    public static GameManager Instance { get; private set; }

    private const string PLAYER_PREFS_BEST_SCORE = "BestScore";

    private enum State {
        WaitingToStart,
        GamePlaying,
        PreparingGameOver,
        GameOver,
    }

    public event EventHandler OnStateChanged;
    public event EventHandler OnScoreUpdated;

    [SerializeField] private float preparingGameOverTimerMax = 3f;

    private State state;
    private int pipesPassed = 0;
    // Separated so it's possible to implement custom score (ex. time)
    private int score = 0;
    private int bestScore;
    // Used for displaying score animation in gameover UI
    private int previousBestScore;
    private float preparingGameOverTimer;

    private void Awake() {
        if (Instance != null) {
            Debug.LogError("There is more than one GameManager instance!");
        }
        Instance = this;

        state = State.WaitingToStart;
        SetUpGame();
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
            case State.PreparingGameOver:
                preparingGameOverTimer -= Time.deltaTime;
                if (preparingGameOverTimer <= 0f) {
                    ChangeState(State.GameOver);
                }

                break;
            case State.GameOver:
                if (score > bestScore) {
                    bestScore = score;

                    PlayerPrefs.SetInt(PLAYER_PREFS_BEST_SCORE, bestScore);
                }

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
        score = pipesPassed;

        OnScoreUpdated?.Invoke(this, EventArgs.Empty);
    }

    private void Bird_OnBirdCrashed(object sender, EventArgs e) {
        if (state == State.GamePlaying) {
            ChangeState(State.PreparingGameOver);
        }
    }

    private void GameInput_OnFlyAction(object sender, EventArgs e) {
        if (state == State.WaitingToStart) {
            ChangeState(State.GamePlaying);
        }
    }

    private void SetUpGame() {
        bestScore = PlayerPrefs.GetInt(PLAYER_PREFS_BEST_SCORE, 0);
        previousBestScore = bestScore;
    }

    private void ChangeState(State state) {
        this.state = state;

        switch (state) {
            case State.WaitingToStart:
                SetUpGame();
                break;
            case State.PreparingGameOver:
                preparingGameOverTimer = preparingGameOverTimerMax;

                break;
        }

        OnStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public bool IsWaitingToStart() {
        return state == State.WaitingToStart;
    }

    public bool IsGamePlaying() {
        return state == State.GamePlaying;
    }

    public bool IsPreparingGameOver() {
        return state == State.PreparingGameOver;
    }

    public bool IsGameOver() {
        return state == State.GameOver;
    }

    public int GetScore() {
        return score;
    }

    public int GetPreviousBestScore() {
        return previousBestScore;
    }

    public void RestartGame() {
        ChangeState(State.WaitingToStart);
    }
}
