using System;
using System.Collections;
using TrafficChaos.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace TrafficChaos.Core
{
    public struct ShiftResultData
    {
        public string MapId;
        public string SceneName;
        public int Score;
        public int TargetScore;
        public int MaxComboStreak;
        public bool IsWin;
        public bool IsNewHighScore;
        public string Reason;
    }

    /// <summary>
    /// Mengatur alur permainan: countdown, combo multiplier, fase Jam Sibuk, timer shift, nyawa, pause, dan hasil akhir.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public const string MainMenuSceneName = "MainMenu";
        public const string GameOverSceneName = "GameOver";

        [Header("Shift Rules")]
        [SerializeField] private string _mapId = "ThreeWays";
        [SerializeField] private int _targetScore = 20;
        [SerializeField] private float _shiftDurationSeconds = 90f;
        [SerializeField] private float _rushHourThresholdSeconds = 30f;
        [SerializeField] private int _maxLives = 3;
        [SerializeField] private int _countdownSeconds = 3;

        [Header("Camera Shake")]
        [SerializeField] private float _shakeDuration = 0.25f;
        [SerializeField] private float _shakeMagnitude = 0.14f;

        public static ShiftResultData LastResult { get; private set; }
        public static bool CanAcceptGameplayInput { get; private set; } = true;

        public string MapId => _mapId;
        public int Score { get; private set; }
        public int TargetScore => _targetScore;
        public float RemainingTime { get; private set; }
        public int Lives { get; private set; }
        public int MaxLives => _maxLives;
        public int ComboStreak { get; private set; }
        public int ComboMultiplier { get; private set; } = 1;
        public int MaxComboStreak { get; private set; }
        public bool HasStarted { get; private set; }
        public bool IsRushHour { get; private set; }
        public bool IsPaused { get; private set; }
        public bool IsGameEnded { get; private set; }

        public event Action OnStatsChanged;
        public event Action<bool> OnPauseStateChanged;
        public event Action OnGameplayStarted;
        public event Action OnRushHourStarted;
        public event Action<string, Color> OnCountdownTick;
        public event Action<string> OnAlertMessage;

        private Camera _mainCamera;
        private Vector3 _cameraOrigin;
        private Coroutine _shakeCoroutine;

        private void Awake()
        {
            Score = 0;
            Lives = _maxLives;
            ComboStreak = 0;
            ComboMultiplier = 1;
            MaxComboStreak = 0;
            RemainingTime = _shiftDurationSeconds;
            HasStarted = _countdownSeconds <= 0;
            CanAcceptGameplayInput = HasStarted;
            IsRushHour = false;
            IsPaused = false;
            IsGameEnded = false;
            Time.timeScale = 1f;

            _mainCamera = Camera.main;
            if (_mainCamera != null)
            {
                _cameraOrigin = _mainCamera.transform.position;
            }
        }

        private void OnEnable()
        {
            DespawnZone.OnAnyVehicleExited += HandleVehicleExited;
            CarController.OnAnyVehicleCrashed += HandleVehicleCrashed;
            CarController.OnAnyVehiclePatienceExpired += HandleVehiclePatienceExpired;
            CarController.OnAnyAmbulanceSpawned += HandleAmbulanceSpawned;
        }

        private void OnDisable()
        {
            DespawnZone.OnAnyVehicleExited -= HandleVehicleExited;
            CarController.OnAnyVehicleCrashed -= HandleVehicleCrashed;
            CarController.OnAnyVehiclePatienceExpired -= HandleVehiclePatienceExpired;
            CarController.OnAnyAmbulanceSpawned -= HandleAmbulanceSpawned;
            CanAcceptGameplayInput = true;
            Time.timeScale = 1f;
        }

        private void Start()
        {
            AudioListener.volume = SaveManager.GetVolume();
            OnStatsChanged?.Invoke();

            if (!HasStarted)
            {
                StartCoroutine(CountdownRoutine());
            }
            else
            {
                Debug.Log($"[GameManager] Shift '{_mapId}' dimulai! Bertahan selama {_shiftDurationSeconds} detik.");
                OnGameplayStarted?.Invoke();
            }
        }

        private IEnumerator CountdownRoutine()
        {
            WaitForSeconds stepDelay = new WaitForSeconds(0.9f);
            Color[] stepColors =
            {
                new Color(0.96f, 0.34f, 0.30f, 1f),
                new Color(0.98f, 0.78f, 0.22f, 1f),
                new Color(0.45f, 0.88f, 0.45f, 1f)
            };

            for (int i = _countdownSeconds; i >= 1; i--)
            {
                Color color = stepColors[Mathf.Clamp(_countdownSeconds - i, 0, stepColors.Length - 1)];
                Debug.Log($"[GameManager] Countdown: {i}");
                OnCountdownTick?.Invoke(i.ToString(), color);
                yield return stepDelay;
            }

            HasStarted = true;
            CanAcceptGameplayInput = true;
            Debug.Log($"[GameManager] GO! Shift '{_mapId}' dimulai ({_shiftDurationSeconds} detik).");
            OnCountdownTick?.Invoke("GO!", new Color(0.28f, 0.90f, 0.44f, 1f));
            OnGameplayStarted?.Invoke();

            yield return new WaitForSeconds(0.6f);
            OnCountdownTick?.Invoke(string.Empty, Color.clear);
        }

        private void Update()
        {
            if (!HasStarted)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame && !IsGameEnded)
            {
                TogglePause();
            }

            if (IsPaused || IsGameEnded)
            {
                return;
            }

            RemainingTime -= Time.deltaTime;

            if (!IsRushHour && RemainingTime <= _rushHourThresholdSeconds && RemainingTime > 0f)
            {
                IsRushHour = true;
                Debug.Log("[GameManager] FASE JAM SIBUK (30 detik terakhir)! Spawn kendaraan dipercepat.");
                OnRushHourStarted?.Invoke();
                OnAlertMessage?.Invoke("JAM SIBUK! Laju kendaraan meningkat!");
            }

            if (RemainingTime <= 0f)
            {
                RemainingTime = 0f;
                OnStatsChanged?.Invoke();

                EndShift(true, $"Shift selesai! Kamu bertahan dan meloloskan total skor {Score}.");
                return;
            }

            OnStatsChanged?.Invoke();
        }

        public void TogglePause()
        {
            if (!HasStarted || IsGameEnded)
            {
                return;
            }

            IsPaused = !IsPaused;
            CanAcceptGameplayInput = !IsPaused;
            Time.timeScale = IsPaused ? 0f : 1f;
            Debug.Log($"[GameManager] Game {(IsPaused ? "PAUSED" : "RESUMED")}.");
            OnPauseStateChanged?.Invoke(IsPaused);
        }

        public void ResumeGame()
        {
            if (IsPaused)
            {
                TogglePause();
            }
        }

        public void RestartScene()
        {
            Time.timeScale = 1f;
            string currentScene = SceneManager.GetActiveScene().name;
            Debug.Log($"[GameManager] Mengulang scene '{currentScene}'.");
            SceneManager.LoadScene(currentScene);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            Debug.Log("[GameManager] Kembali ke MainMenu.");
            SceneManager.LoadScene(MainMenuSceneName);
        }

        private void HandleVehicleExited(CarController car)
        {
            if (IsGameEnded || car == null)
            {
                return;
            }

            ComboStreak++;
            if (ComboStreak > MaxComboStreak)
            {
                MaxComboStreak = ComboStreak;
            }

            int previousMultiplier = ComboMultiplier;
            ComboMultiplier = ComboStreak >= 10 ? 3 : (ComboStreak >= 5 ? 2 : 1);
            if (ComboMultiplier > previousMultiplier)
            {
                Debug.Log($"[GameManager] COMBO NAIK menjadi x{ComboMultiplier} ({ComboStreak} beruntun)!");
            }

            int gainedScore = car.ScoreValue * ComboMultiplier;
            Score += gainedScore;

            if (car.IsPriorityAmbulance)
            {
                if (Lives < _maxLives)
                {
                    Lives++;
                    Debug.Log($"[GameManager] Ambulans lolos! +{gainedScore} Skor & +1 Nyawa ({Lives}/{_maxLives}).");
                    OnAlertMessage?.Invoke($"AMBULANS LOLOS! +{gainedScore} Skor & +1 Nyawa!");
                }
                else
                {
                    Debug.Log($"[GameManager] Ambulans lolos! +{gainedScore} Skor.");
                    OnAlertMessage?.Invoke($"AMBULANS LOLOS! +{gainedScore} Skor!");
                }
            }

            OnStatsChanged?.Invoke();
        }

        private void HandleAmbulanceSpawned(CarController ambulance)
        {
            if (!IsGameEnded)
            {
                OnAlertMessage?.Invoke("AMBULANS PRIORITAS! Beri jalan segera!");
            }
        }

        private void HandleVehicleCrashed(CarController car)
        {
            TriggerCameraShake();
            ResetCombo();
            LoseLife("Tabrakan di persimpangan!");
        }

        private void HandleVehiclePatienceExpired(CarController car)
        {
            ResetCombo();
            LoseLife("Kendaraan kehabisan kesabaran mengantre!");
        }

        private void ResetCombo()
        {
            if (ComboStreak > 0)
            {
                Debug.Log($"[GameManager] Combo {ComboStreak} (x{ComboMultiplier}) terputus!");
            }

            ComboStreak = 0;
            ComboMultiplier = 1;
        }

        private void LoseLife(string cause)
        {
            if (IsGameEnded)
            {
                return;
            }

            Lives = Mathf.Max(0, Lives - 1);
            Debug.LogWarning($"[GameManager] Nyawa berkurang ({cause}) -> Sisa nyawa: {Lives}/{_maxLives}.");
            OnStatsChanged?.Invoke();

            if (Lives <= 0)
            {
                EndShift(false, $"Lalu lintas kacau ({cause}) Nyawa habis.");
            }
        }

        private void EndShift(bool isWin, string reason)
        {
            if (IsGameEnded)
            {
                return;
            }

            IsGameEnded = true;
            CanAcceptGameplayInput = false;
            Time.timeScale = 1f;

            bool isNewBest = SaveManager.TrySaveHighScore(_mapId, Score);
            if (isWin)
            {
                SaveManager.SetMapCleared(_mapId);
            }

            LastResult = new ShiftResultData
            {
                MapId = _mapId,
                SceneName = SceneManager.GetActiveScene().name,
                Score = Score,
                TargetScore = _targetScore,
                MaxComboStreak = MaxComboStreak,
                IsWin = isWin,
                IsNewHighScore = isNewBest,
                Reason = reason
            };

            Debug.Log($"[GameManager] Shift berakhir | Menang: {isWin} | Skor: {Score} | MaxCombo: {MaxComboStreak} | Alasan: {reason}");
            SceneManager.LoadScene(GameOverSceneName);
        }

        private void TriggerCameraShake()
        {
            if (_mainCamera == null)
            {
                _mainCamera = Camera.main;
                if (_mainCamera == null) return;
                _cameraOrigin = _mainCamera.transform.position;
            }

            if (_shakeCoroutine != null)
            {
                StopCoroutine(_shakeCoroutine);
            }

            _shakeCoroutine = StartCoroutine(CameraShakeRoutine());
        }

        private IEnumerator CameraShakeRoutine()
        {
            float elapsed = 0f;
            while (elapsed < _shakeDuration)
            {
                if (_mainCamera != null)
                {
                    Vector2 offset = UnityEngine.Random.insideUnitCircle * _shakeMagnitude;
                    _mainCamera.transform.position = _cameraOrigin + new Vector3(offset.x, offset.y, 0f);
                }

                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            if (_mainCamera != null)
            {
                _mainCamera.transform.position = _cameraOrigin;
            }

            _shakeCoroutine = null;
        }
    }
}
