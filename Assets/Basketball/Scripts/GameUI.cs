using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WallShot
{
    public sealed class GameUI : MonoBehaviour
    {
        [SerializeField] GameManager gameManager;
        [SerializeField] HoopPlacement placement;
        [SerializeField] RectTransform safeAreaRoot;
        [SerializeField] TMP_Text scoreText;
        [SerializeField] TMP_Text timerText;
        [SerializeField] TMP_Text instructionsText;
        [SerializeField] GameObject gameOverPanel;
        [SerializeField] TMP_Text finalScoreText;
        [SerializeField] Button playAgainButton;
        [SerializeField] Button repositionButton;
        [SerializeField] TMP_Text feedbackText;
        [SerializeField] GameObject feedbackPanel;
        [SerializeField, Min(.2f)] float feedbackDuration = 1.5f;
        double feedbackUntil;

        void Awake()
        {
            if (!gameManager || !placement || !safeAreaRoot || !scoreText || !timerText ||
                !instructionsText || !gameOverPanel || !finalScoreText || !playAgainButton ||
                !repositionButton || !feedbackText || !feedbackPanel)
            {
                Debug.LogError("Game UI needs setup. Run Tools > AR Basketball > Setup Prototype.", this);
                enabled = false;
            }
        }

        void OnEnable()
        {
            if (gameManager)
            {
                gameManager.Changed += Refresh;
                gameManager.FeedbackRequested += ShowFeedback;
            }
            if (playAgainButton) playAgainButton.onClick.AddListener(PlayAgain);
            if (repositionButton) repositionButton.onClick.AddListener(Reposition);
        }

        void OnDisable()
        {
            if (gameManager)
            {
                gameManager.Changed -= Refresh;
                gameManager.FeedbackRequested -= ShowFeedback;
            }
            if (playAgainButton) playAgainButton.onClick.RemoveListener(PlayAgain);
            if (repositionButton) repositionButton.onClick.RemoveListener(Reposition);
            feedbackUntil = 0;
        }

        void PlayAgain() { if (gameManager) gameManager.PlayAgain(); }
        void Reposition() { if (gameManager) gameManager.RepositionHoop(); }

        void ShowFeedback(string message)
        {
            feedbackText.text = message;
            feedbackUntil = string.IsNullOrEmpty(message) ? 0 : Time.unscaledTimeAsDouble + feedbackDuration;
            feedbackPanel.SetActive(Time.unscaledTimeAsDouble < feedbackUntil);
        }

        void LateUpdate()
        {
            var safe = Screen.safeArea;
            safeAreaRoot.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
            safeAreaRoot.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);
            safeAreaRoot.offsetMin = Vector2.zero;
            safeAreaRoot.offsetMax = Vector2.zero;
            Refresh();
        }

        void Refresh()
        {
            if (!enabled) return;
            scoreText.text = $"Score {gameManager.Score}";
            int seconds = Mathf.CeilToInt(gameManager.RemainingTime);
            timerText.text = $"{seconds / 60:00}:{seconds % 60:00}";
            bool ended = gameManager.State == GameState.GameOver;
            gameOverPanel.SetActive(ended);
            repositionButton.gameObject.SetActive(gameManager.State != GameState.Scanning);
            playAgainButton.interactable = ended;
            feedbackPanel.SetActive(Time.unscaledTimeAsDouble < feedbackUntil);
            finalScoreText.text = $"Final score {gameManager.Score}";
            if (ended) instructionsText.text = "Time's up!";
            else if (gameManager.State == GameState.Playing)
                instructionsText.text = placement.CanShoot ? "Swipe up to shoot." : "Tracking lost. Move your device slowly.";
            else instructionsText.text = placement.StatusMessage;
        }
    }
}
