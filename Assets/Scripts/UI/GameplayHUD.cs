using TMPro;
using TrafficChaos.Core;
using UnityEngine;

namespace TrafficChaos.UI
{
    /// <summary>
    /// Menampilkan HUD selama gameplay (Skor/Target, Sisa Waktu, Nyawa) dan mengontrol Panel Pause.
    /// </summary>
    public class GameplayHUD : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private TextMeshProUGUI _timerText;
        [SerializeField] private TextMeshProUGUI _livesText;
        [SerializeField] private GameObject _pausePanel;

        private void Awake()
        {
            if (_gameManager == null)
            {
                _gameManager = FindAnyObjectByType<GameManager>();
            }
        }

        private void OnEnable()
        {
            if (_gameManager == null)
            {
                _gameManager = FindAnyObjectByType<GameManager>();
            }

            if (_gameManager != null)
            {
                _gameManager.OnStatsChanged += RefreshHUD;
                _gameManager.OnPauseStateChanged += HandlePauseChanged;
            }
        }

        private void OnDisable()
        {
            if (_gameManager != null)
            {
                _gameManager.OnStatsChanged -= RefreshHUD;
                _gameManager.OnPauseStateChanged -= HandlePauseChanged;
            }
        }

        private void Start()
        {
            if (_pausePanel != null)
            {
                _pausePanel.SetActive(false);
            }

            RefreshHUD();
        }

        public void OnPauseButtonClicked()
        {
            if (_gameManager != null)
            {
                _gameManager.TogglePause();
            }
        }

        public void OnResumeButtonClicked()
        {
            if (_gameManager != null)
            {
                _gameManager.ResumeGame();
            }
        }

        public void OnRetryButtonClicked()
        {
            if (_gameManager != null)
            {
                _gameManager.RestartScene();
            }
        }

        public void OnMainMenuButtonClicked()
        {
            if (_gameManager != null)
            {
                _gameManager.ReturnToMainMenu();
            }
        }

        private void RefreshHUD()
        {
            if (_gameManager == null)
            {
                return;
            }

            if (_scoreText != null)
            {
                _scoreText.text = $"Skor: {_gameManager.Score} / {_gameManager.TargetScore}";
            }

            if (_timerText != null)
            {
                int totalSec = Mathf.CeilToInt(_gameManager.RemainingTime);
                int min = totalSec / 60;
                int sec = totalSec % 60;
                _timerText.text = $"Waktu: {min:00}:{sec:00}";
            }

            if (_livesText != null)
            {
                _livesText.text = $"Nyawa: {_gameManager.Lives} / {_gameManager.MaxLives}";
            }
        }

        private void HandlePauseChanged(bool isPaused)
        {
            if (_pausePanel != null)
            {
                _pausePanel.SetActive(isPaused);
            }
        }
    }
}
