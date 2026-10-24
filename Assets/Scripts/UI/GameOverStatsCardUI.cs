using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverStatsCardUI : MonoBehaviour {
    private enum State {
        Inactive,
        Animation,
        UpdatingVisual,
        Active,
    }

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI bestScoreText;
    [SerializeField] private Image medalImage;
    [SerializeField] private Image newRecordImage;
    [SerializeField] private List<MedalSO> medalSOList;
    [SerializeField] private float animationTimerMax = .5f;
    [SerializeField] private float minScoreUpdateSpeed = 5f;
    [SerializeField] private float maxScoreUpdateSpeed = 50f;

    private State state = State.Animation;
    private float animationTimer;
    private Action onUpdateVisualFinishAction;
    private bool isScoreUpdateFinished;
    private int score;
    private int previousBestScore;
    private float currentDisplayingScoreFloat;
    private int currentDisplayingScore;
    private float scoreUpdateSpeed;

    private void Awake() {
        medalSOList.Sort((medalSO1, medalSO2) => medalSO1.minScore.CompareTo((medalSO2.minScore)));
    }

    private void Start() {
        Hide();
    }

    private void Update() {
        switch (state) {
            case State.Inactive:
                break;
            case State.Animation:
                animationTimer -= Time.deltaTime;
                if (animationTimer <= 0f) {
                    currentDisplayingScoreFloat = 0f;
                    currentDisplayingScore = 0;
                    isScoreUpdateFinished = false;

                    state = State.UpdatingVisual;
                }

                break;
            case State.UpdatingVisual:
                if (!isScoreUpdateFinished) {
                    UpdateScore();
                } else {
                    UpdateMedal();
                    if (GameManager.Instance.IsNewRecord()) {
                        newRecordImage.gameObject.SetActive(true);
                    }

                    state = State.Active;
                    onUpdateVisualFinishAction();
                }

                break;
            case State.Active:
                break;
            default:
                throw new NotImplementedException($"State {state} not implemented!");
        }
    }

    private void UpdateScore() {
        if (score == 0) {
            isScoreUpdateFinished = true;
        }

        currentDisplayingScoreFloat += Time.deltaTime * scoreUpdateSpeed;
        int newCurrentDisplayingScore = Mathf.FloorToInt(currentDisplayingScoreFloat);

        if (newCurrentDisplayingScore > currentDisplayingScore) {
            currentDisplayingScore = newCurrentDisplayingScore;
            scoreText.text = currentDisplayingScore.ToString();

            if (currentDisplayingScore > previousBestScore) {
                bestScoreText.text = currentDisplayingScore.ToString();
            }

            if (currentDisplayingScore >= score) {
                isScoreUpdateFinished = true;
            }
        }
    }

    private void UpdateMedal() {
        MedalSO currentMedalSO = null;
        foreach (MedalSO medalSO in medalSOList) {
            if (score >= medalSO.minScore) {
                currentMedalSO = medalSO;
            } else {
                break;
            }
        }

        if (currentMedalSO != null) {
            medalImage.sprite = currentMedalSO.sprite;
            medalImage.gameObject.SetActive(true);
        } else {
            medalImage.gameObject.SetActive(false);
        }
    }

    public void Show(Action onUpdateVisualFinishAction) {
        gameObject.SetActive(true);

        animationTimer = animationTimerMax;
        this.onUpdateVisualFinishAction = onUpdateVisualFinishAction;
        state = State.Animation;
        score = GameManager.Instance.GetScore();
        previousBestScore = GameManager.Instance.GetPreviousBestScore();

        float scoreFloat = (float)score;
        if (scoreFloat > maxScoreUpdateSpeed) {
            scoreUpdateSpeed = maxScoreUpdateSpeed;
        } else if (scoreFloat < minScoreUpdateSpeed) {
            scoreUpdateSpeed = minScoreUpdateSpeed;
        } else {
            scoreUpdateSpeed = scoreFloat;
        }

        scoreText.text = "0";
        bestScoreText.text = previousBestScore.ToString();
        medalImage.gameObject.SetActive(false);
        newRecordImage.gameObject.SetActive(false);
    }

    public void Hide() {
        state = State.Inactive;
        gameObject.SetActive(false);
    }
}
