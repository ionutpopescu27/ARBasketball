using System;
using UnityEngine;

namespace WallShot
{
    public enum GameState { Scanning, Playing, GameOver }

    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] HoopPlacement placement;
        [SerializeField] BallController ballController;
        [SerializeField, Min(1f)] float gameDuration = 60f;
        double roundDeadline;

        public GameState State { get; private set; } = GameState.Scanning;
        public int Score { get; private set; }
        public bool IsPlaying => State == GameState.Playing && Time.unscaledTimeAsDouble < roundDeadline;
        public bool CanSpawnBall => State == GameState.Scanning || IsPlaying;
        public float RemainingTime => State == GameState.Scanning ? Mathf.Max(1f, gameDuration) :
            State == GameState.GameOver ? 0f : Mathf.Max(0f, (float)(roundDeadline - Time.unscaledTimeAsDouble));
        public event Action Changed;
        public event Action<string> FeedbackRequested;

        void Awake()
        {
            if (!placement || !ballController)
            {
                Debug.LogError("Game Manager needs setup. Run Tools > AR Basketball > Setup Prototype.", this);
                enabled = false;
            }
        }

        void OnEnable()
        {
            if (ballController) ballController.BasketScored += OnBasketScored;
        }

        void OnDisable()
        {
            if (ballController) ballController.BasketScored -= OnBasketScored;
        }

        void Update()
        {
            // Wait for both successful anchoring and a ready ball before starting.
            if (State == GameState.Scanning && placement.CanShoot && ballController.IsReady)
                BeginRound("Hoop placed!");
            else if (State == GameState.Playing && !IsPlaying)
            {
                State = GameState.GameOver;
                ballController.StopGameplay();
                Changed?.Invoke();
            }
        }

        void BeginRound(string feedback)
        {
            Score = 0;
            roundDeadline = Time.unscaledTimeAsDouble + Mathf.Max(1f, gameDuration);
            State = GameState.Playing;
            Changed?.Invoke();
            FeedbackRequested?.Invoke(feedback);
        }

        public void PlayAgain()
        {
            // Changing state synchronously prevents repeated UI clicks from restarting twice.
            if (!isActiveAndEnabled || State != GameState.GameOver || !placement || !ballController) return;
            if (!placement.HasHoop)
            {
                RepositionHoop();
                return;
            }
            if (!placement.CanShoot)
            {
                FeedbackRequested?.Invoke(placement.ShootingInstruction);
                return;
            }
            State = GameState.Scanning;
            Score = 0;
            roundDeadline = 0;
            placement.ResetShotState();
            ballController.ResetRound();
            if (ballController.PrepareBall()) BeginRound("New round!");
            else Changed?.Invoke();
        }

        public void ShowShotFeedback(string message)
        {
            if (IsPlaying) FeedbackRequested?.Invoke(message);
        }

        public void RepositionHoop()
        {
            if (!isActiveAndEnabled || State == GameState.Scanning || !placement || !ballController) return;
            State = GameState.Scanning;
            Score = 0;
            roundDeadline = 0;
            ballController.ResetRound();
            placement.ResetPlacement();
            FeedbackRequested?.Invoke(string.Empty);
            Changed?.Invoke();
        }

        void OnBasketScored(Basketball ball)
        {
            if (!IsPlaying) return;
            Score++;
            Changed?.Invoke();
            FeedbackRequested?.Invoke("Basket! +1");
        }
    }
}
