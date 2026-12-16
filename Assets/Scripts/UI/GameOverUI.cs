using TMPro;
using TrafficChaos.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TrafficChaos.UI
{
    /// <summary>
    /// Menampilkan hasil akhir shift (Menang/Game Over), skor akhir, high score map, dan tombol Retry/Main Menu.
    /// </summary>
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _reasonText;
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private TextMeshProUGUI _highScoreText;

        [Header("Title Colors")]
        [SerializeField] private Color _winColor = new Color(0.28f, 0.84f, 0.42f, 1f);
        [SerializeField] private Color _loseColor = new Color(0.95f, 0.30f, 0.28f, 1f);

        private string _retrySceneName = "Gameplay_ThreeWays";

        private void Start()
        {
            Time.timeScale = 1f;
            ShiftResultData result = GameManager.LastResult;

            if (!string.IsNullOrEmpty(result.SceneName))
            {
                _retrySceneName = result.SceneName;
            }

            string mapId = string.IsNullOrEmpty(result.MapId) ? "ThreeWays" : result.MapId;
            int bestScore = SaveManager.GetHighScore(mapId);

            if (_titleText != null)
            {
                _titleText.text = result.IsWin ? "SHIFT SELESAI (MENANG!)" : "GAME OVER";
                _titleText.color = result.IsWin ? _winColor : _loseColor;
            }

            if (_reasonText != null)
            {
                _reasonText.text = string.IsNullOrEmpty(result.Reason)
                    ? "Sesi permainan berakhir."
                    : result.Reason;
            }

            if (_scoreText != null)
            {
                _scoreText.text = result.MaxComboStreak > 0
                    ? $"Skor Akhir: {result.Score} | Max Combo: {result.MaxComboStreak}"
                    : $"Skor Akhir: {result.Score}";
            }

            if (_highScoreText != null)
            {
                string newRecordTag = result.IsNewHighScore ? " [REKOR BARU!]" : string.Empty;
                _highScoreText.text = $"High Score ({mapId}): {bestScore}{newRecordTag}";
            }

            Debug.Log($"[GameOverUI] Menampilkan hasil untuk '{mapId}' -> Win={result.IsWin}, Score={result.Score}, Best={bestScore}.");
        }

        public void RetryLevel()
        {
            Debug.Log($"[GameOverUI] Mengulang '{_retrySceneName}'...");
            SceneManager.LoadScene(_retrySceneName);
        }

        public void BackToMainMenu()
        {
            Debug.Log("[GameOverUI] Kembali ke MainMenu...");
            SceneManager.LoadScene(GameManager.MainMenuSceneName);
        }
    }
}
