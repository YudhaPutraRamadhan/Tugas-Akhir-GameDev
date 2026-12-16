using UnityEngine;

namespace TrafficChaos.Core
{
    /// <summary>
    /// Mengelola penyimpanan dan pembacaan data permanen (High Score, Status Map Cleared, Volume) via PlayerPrefs.
    /// </summary>
    public static class SaveManager
    {
        private const string HighScorePrefix = "TrafficChaos_HighScore_";
        private const string ClearedPrefix = "TrafficChaos_Cleared_";
        private const string VolumeKey = "TrafficChaos_MasterVolume";

        public static int GetHighScore(string mapId)
        {
            return PlayerPrefs.GetInt(HighScorePrefix + mapId, 0);
        }

        public static bool TrySaveHighScore(string mapId, int score)
        {
            int currentBest = GetHighScore(mapId);
            if (score > currentBest)
            {
                PlayerPrefs.SetInt(HighScorePrefix + mapId, score);
                PlayerPrefs.Save();
                Debug.Log($"[SaveManager] High Score baru untuk '{mapId}': {score} (sebelumnya {currentBest}).");
                return true;
            }

            return false;
        }

        public static bool IsMapCleared(string mapId)
        {
            return PlayerPrefs.GetInt(ClearedPrefix + mapId, 0) == 1;
        }

        public static void SetMapCleared(string mapId)
        {
            if (!IsMapCleared(mapId))
            {
                PlayerPrefs.SetInt(ClearedPrefix + mapId, 1);
                PlayerPrefs.Save();
                Debug.Log($"[SaveManager] Map '{mapId}' ditandai CLEARED!");
            }
        }

        public static float GetVolume()
        {
            return PlayerPrefs.GetFloat(VolumeKey, 0.8f);
        }

        public static void SetVolume(float volume)
        {
            float clamped = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat(VolumeKey, clamped);
            PlayerPrefs.Save();
        }
    }
}
