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
        [SerializeField] private TextMeshProUGUI _countdownText;
        [SerializeField] private GameObject _pausePanel;

        private void Awake()
        {
            if (_gameManager == null)
            {
                _gameManager = FindAnyObjectByType<GameManager>();
            }

            EnsureCountdownText();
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
                _gameManager.OnCountdownTick += HandleCountdownTick;
            }
        }

        private void OnDisable()
        {
            if (_gameManager != null)
            {
                _gameManager.OnStatsChanged -= RefreshHUD;
                _gameManager.OnPauseStateChanged -= HandlePauseChanged;
                _gameManager.OnCountdownTick -= HandleCountdownTick;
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
                _scoreText.text = $"Skor: {_gameManager.Score}";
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

        private void HandleCountdownTick(string label, Color color)
        {
            if (_countdownText == null)
            {
                return;
            }

            bool hasLabel = !string.IsNullOrEmpty(label);
            _countdownText.gameObject.SetActive(hasLabel);
            if (hasLabel)
            {
                _countdownText.text = label;
                _countdownText.color = color;
            }
        }

        private void EnsureCountdownText()
        {
            if (_countdownText != null)
            {
                _countdownText.gameObject.SetActive(false);
                return;
            }

            GameObject countdownObj = new GameObject("CountdownText");
            countdownObj.transform.SetParent(transform, false);

            // Letakkan di urutan sebelum PausePanel agar tidak menutupi menu Pause jika muncul
            if (_pausePanel != null)
            {
                countdownObj.transform.SetSiblingIndex(_pausePanel.transform.GetSiblingIndex());
            }

            _countdownText = countdownObj.AddComponent<TextMeshProUGUI>();
            if (_scoreText != null && _scoreText.font != null)
            {
                _countdownText.font = _scoreText.font;
            }

            _countdownText.fontSize = 160f;
            _countdownText.fontStyle = FontStyles.Bold;
            _countdownText.alignment = TextAlignmentOptions.Center;
            _countdownText.raycastTarget = false;

            RectTransform rt = _countdownText.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(600f, 220f);

            countdownObj.SetActive(false);
        }
    }
}
