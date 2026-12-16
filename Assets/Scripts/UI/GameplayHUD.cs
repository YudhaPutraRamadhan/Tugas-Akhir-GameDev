using System.Collections;
using TMPro;
using TrafficChaos.Core;
using UnityEngine;

namespace TrafficChaos.UI
{
    /// <summary>
    /// Menampilkan HUD selama gameplay (Skor, Combo, Jam Sibuk, Sisa Waktu, Nyawa, Countdown, Alert) dan Panel Pause.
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

        private TextMeshProUGUI _comboText;
        private TextMeshProUGUI _rushHourText;
        private TextMeshProUGUI _alertText;
        private Coroutine _rushHourBlinkCoroutine;
        private Coroutine _alertCoroutine;

        private void Awake()
        {
            if (_gameManager == null)
            {
                _gameManager = FindAnyObjectByType<GameManager>();
            }

            EnsureDynamicTexts();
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
                _gameManager.OnRushHourStarted += HandleRushHourStarted;
                _gameManager.OnAlertMessage += HandleAlertMessage;
            }
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            _rushHourBlinkCoroutine = null;
            _alertCoroutine = null;

            if (_gameManager != null)
            {
                _gameManager.OnStatsChanged -= RefreshHUD;
                _gameManager.OnPauseStateChanged -= HandlePauseChanged;
                _gameManager.OnCountdownTick -= HandleCountdownTick;
                _gameManager.OnRushHourStarted -= HandleRushHourStarted;
                _gameManager.OnAlertMessage -= HandleAlertMessage;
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

            UpdateComboText();
        }

        private void UpdateComboText()
        {
            if (_comboText == null || _gameManager == null)
            {
                return;
            }

            int mult = _gameManager.ComboMultiplier;
            int streak = _gameManager.ComboStreak;

            if (mult >= 3)
            {
                _comboText.text = $"COMBO x{mult} ({streak} beruntun!)";
                _comboText.color = new Color(1f, 0.55f, 0.15f, 1f);
            }
            else if (mult == 2)
            {
                _comboText.text = $"Combo x{mult} ({streak} beruntun)";
                _comboText.color = new Color(1f, 0.88f, 0.25f, 1f);
            }
            else
            {
                _comboText.text = streak > 0 ? $"Combo x1 ({streak}/5)" : "Combo: x1";
                _comboText.color = new Color(0.85f, 0.90f, 0.95f, 0.9f);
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

        private void HandleRushHourStarted()
        {
            if (_rushHourText == null)
            {
                return;
            }

            _rushHourText.gameObject.SetActive(true);
            if (_rushHourBlinkCoroutine != null)
            {
                StopCoroutine(_rushHourBlinkCoroutine);
            }
            _rushHourBlinkCoroutine = StartCoroutine(RushHourBlinkRoutine());
        }

        private void HandleAlertMessage(string message)
        {
            if (_alertText == null || string.IsNullOrEmpty(message))
            {
                return;
            }

            if (_alertCoroutine != null)
            {
                StopCoroutine(_alertCoroutine);
            }
            _alertCoroutine = StartCoroutine(ShowAlertRoutine(message));
        }

        private IEnumerator RushHourBlinkRoutine()
        {
            WaitForSeconds blinkDelay = new WaitForSeconds(0.45f);
            Color redTone = new Color(1f, 0.28f, 0.25f, 1f);
            Color orangeTone = new Color(1f, 0.72f, 0.20f, 1f);
            bool toggle = true;

            while (true)
            {
                _rushHourText.color = toggle ? redTone : orangeTone;
                toggle = !toggle;
                yield return blinkDelay;
            }
        }

        private IEnumerator ShowAlertRoutine(string message)
        {
            _alertText.text = message;
            _alertText.gameObject.SetActive(true);
            yield return new WaitForSeconds(2.6f);
            _alertText.gameObject.SetActive(false);
            _alertCoroutine = null;
        }

        private void EnsureDynamicTexts()
        {
            if (_countdownText == null)
            {
                _countdownText = CreateDynamicText(
                    "CountdownText",
                    anchor: new Vector2(0.5f, 0.5f),
                    pivot: new Vector2(0.5f, 0.5f),
                    anchoredPos: Vector2.zero,
                    size: new Vector2(600f, 220f),
                    fontSize: 160f,
                    alignment: TextAlignmentOptions.Center,
                    color: Color.white
                );
            }
            _countdownText.gameObject.SetActive(false);

            _comboText = CreateDynamicText(
                "ComboText",
                anchor: new Vector2(0f, 1f),
                pivot: new Vector2(0f, 1f),
                anchoredPos: new Vector2(40f, -96f),
                size: new Vector2(440f, 44f),
                fontSize: 26f,
                alignment: TextAlignmentOptions.Left,
                color: Color.white
            );

            _rushHourText = CreateDynamicText(
                "RushHourText",
                anchor: new Vector2(0.5f, 1f),
                pivot: new Vector2(0.5f, 1f),
                anchoredPos: new Vector2(0f, -96f),
                size: new Vector2(560f, 44f),
                fontSize: 28f,
                alignment: TextAlignmentOptions.Center,
                color: new Color(1f, 0.30f, 0.25f, 1f)
            );
            _rushHourText.text = "JAM SIBUK! (SPAWN LEBIH CEPAT)";
            _rushHourText.gameObject.SetActive(false);

            _alertText = CreateDynamicText(
                "AlertText",
                anchor: new Vector2(0.5f, 1f),
                pivot: new Vector2(0.5f, 1f),
                anchoredPos: new Vector2(0f, -142f),
                size: new Vector2(780f, 44f),
                fontSize: 26f,
                alignment: TextAlignmentOptions.Center,
                color: new Color(1f, 0.92f, 0.35f, 1f)
            );
            _alertText.gameObject.SetActive(false);
        }

        private TextMeshProUGUI CreateDynamicText(
            string objName,
            Vector2 anchor,
            Vector2 pivot,
            Vector2 anchoredPos,
            Vector2 size,
            float fontSize,
            TextAlignmentOptions alignment,
            Color color)
        {
            GameObject go = new GameObject(objName);
            go.transform.SetParent(transform, false);

            // Letakkan sebelum PausePanel agar tidak menutupi menu Pause
            if (_pausePanel != null)
            {
                go.transform.SetSiblingIndex(_pausePanel.transform.GetSiblingIndex());
            }

            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            if (_scoreText != null && _scoreText.font != null)
            {
                tmp.font = _scoreText.font;
            }

            tmp.fontSize = fontSize;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = alignment;
            tmp.color = color;
            tmp.raycastTarget = false;

            RectTransform rt = tmp.rectTransform;
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            return tmp;
        }
    }
}
