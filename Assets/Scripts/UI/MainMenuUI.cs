using TMPro;
using TrafficChaos.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TrafficChaos.UI
{
    /// <summary>
    /// Mengelola tampilan dan tombol pada Scene MainMenu (pilih map, high score, slider volume, how to play, quit).
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Map Scenes")]
        [SerializeField] private string _threeWaysScene = "Gameplay_ThreeWays";
        [SerializeField] private string _fourWaysScene = "Gameplay_FourWays";

        [Header("Score & Status Texts")]
        [SerializeField] private TextMeshProUGUI _threeWaysInfoText;
        [SerializeField] private TextMeshProUGUI _fourWaysInfoText;

        [Header("Audio & Panels")]
        [SerializeField] private Slider _volumeSlider;
        [SerializeField] private TextMeshProUGUI _volumeValueText;
        [SerializeField] private GameObject _howToPlayPanel;

        private void OnEnable()
        {
            if (_volumeSlider != null)
            {
                _volumeSlider.onValueChanged.AddListener(HandleVolumeChanged);
            }
        }

        private void OnDisable()
        {
            if (_volumeSlider != null)
            {
                _volumeSlider.onValueChanged.RemoveListener(HandleVolumeChanged);
            }
        }

        private void Start()
        {
            Time.timeScale = 1f;

            float savedVolume = SaveManager.GetVolume();
            AudioListener.volume = savedVolume;

            if (_volumeSlider != null)
            {
                _volumeSlider.SetValueWithoutNotify(savedVolume);
            }
            UpdateVolumeText(savedVolume);

            if (_howToPlayPanel != null)
            {
                _howToPlayPanel.SetActive(false);
            }

            RefreshMapCards();
            Debug.Log("[MainMenuUI] MainMenu siap.");
        }

        public void PlayThreeWays()
        {
            Debug.Log("[MainMenuUI] Membuka map Three-ways...");
            SceneManager.LoadScene(_threeWaysScene);
        }

        public void PlayFourWays()
        {
            Debug.Log("[MainMenuUI] Membuka map Four-ways...");
            SceneManager.LoadScene(_fourWaysScene);
        }

        public void ToggleHowToPlay(bool isOpen)
        {
            if (_howToPlayPanel != null)
            {
                _howToPlayPanel.SetActive(isOpen);
            }
        }

        public void QuitGame()
        {
            Debug.Log("[MainMenuUI] Keluar dari game.");
            Application.Quit();
        }

        private void HandleVolumeChanged(float value)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetVolume(value);
            }
            else
            {
                AudioListener.volume = value;
                SaveManager.SetVolume(value);
            }

            UpdateVolumeText(value);
        }

        private void UpdateVolumeText(float value)
        {
            if (_volumeValueText != null)
            {
                _volumeValueText.text = $"Volume: {Mathf.RoundToInt(value * 100f)}%";
            }
        }

        private void RefreshMapCards()
        {
            if (_threeWaysInfoText != null)
            {
                int best = SaveManager.GetHighScore("ThreeWays");
                string badge = SaveManager.IsMapCleared("ThreeWays") ? "CLEARED" : "BELUM SELESAI";
                _threeWaysInfoText.text = $"High Score: {best} | {badge}";
            }

            if (_fourWaysInfoText != null)
            {
                int best = SaveManager.GetHighScore("FourWays");
                string badge = SaveManager.IsMapCleared("FourWays") ? "CLEARED" : "BELUM SELESAI";
                _fourWaysInfoText.text = $"High Score: {best} | {badge}";
            }
        }
    }
}
