using TrafficChaos.Gameplay;
using UnityEngine;

namespace TrafficChaos.Core
{
    /// <summary>
    /// Singleton pengelola BGM (loop lintas scene) dan SFX gameplay (lampu, klakson, skor, tabrakan).
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource _bgmSource;
        [SerializeField] private AudioSource _sfxSource;

        [Header("Volume Mix")]
        [SerializeField] [Range(0f, 1f)] private float _bgmMixVolume = 0.45f;
        [SerializeField] [Range(0f, 1f)] private float _sfxMixVolume = 1.0f;

        [Header("Audio Clips")]
        [SerializeField] private AudioClip _bgmClip;
        [SerializeField] private AudioClip _lightToggleClip;
        [SerializeField] private AudioClip _honkClip;
        [SerializeField] private AudioClip _ambulanceSirenClip;
        [SerializeField] private AudioClip _scoreClip;
        [SerializeField] private AudioClip _crashClip;

        private bool _isSubscribed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (_bgmSource != null)
            {
                _bgmSource.loop = true;
                _bgmSource.playOnAwake = false;
                _bgmSource.volume = _bgmMixVolume;
            }

            if (_sfxSource != null)
            {
                _sfxSource.loop = false;
                _sfxSource.playOnAwake = false;
                _sfxSource.volume = _sfxMixVolume;
            }

            float savedVolume = SaveManager.GetVolume();
            AudioListener.volume = savedVolume;
            Debug.Log($"[AudioManager] Siap (Master Volume: {Mathf.RoundToInt(savedVolume * 100f)}%).");
        }

        private void OnEnable()
        {
            if (Instance != this || _isSubscribed)
            {
                return;
            }

            TrafficLight.OnAnyLightToggled += HandleLightToggled;
            CarController.OnAnyVehicleHonked += HandleVehicleHonked;
            CarController.OnAnyVehicleCrashed += HandleVehicleCrashed;
            CarController.OnAnyVehiclePatienceExpired += HandleVehiclePatienceExpired;
            CarController.OnAnyAmbulanceSpawned += HandleAmbulanceSpawned;
            DespawnZone.OnAnyVehicleScored += HandleVehicleScored;
            _isSubscribed = true;
        }

        private void OnDisable()
        {
            if (!_isSubscribed)
            {
                return;
            }

            TrafficLight.OnAnyLightToggled -= HandleLightToggled;
            CarController.OnAnyVehicleHonked -= HandleVehicleHonked;
            CarController.OnAnyVehicleCrashed -= HandleVehicleCrashed;
            CarController.OnAnyVehiclePatienceExpired -= HandleVehiclePatienceExpired;
            CarController.OnAnyAmbulanceSpawned -= HandleAmbulanceSpawned;
            DespawnZone.OnAnyVehicleScored -= HandleVehicleScored;
            _isSubscribed = false;
        }

        private void Start()
        {
            PlayBgm();
        }

        public void PlayBgm()
        {
            if (_bgmSource == null || _bgmClip == null)
            {
                Debug.LogWarning("[AudioManager] _bgmSource atau _bgmClip belum di-assign.");
                return;
            }

            if (_bgmSource.clip != _bgmClip)
            {
                _bgmSource.clip = _bgmClip;
            }

            if (!_bgmSource.isPlaying)
            {
                _bgmSource.Play();
                Debug.Log($"[AudioManager] Memutar BGM '{_bgmClip.name}' (Loop).");
            }
        }

        public void SetVolume(float volume)
        {
            float clamped = Mathf.Clamp01(volume);
            AudioListener.volume = clamped;
            SaveManager.SetVolume(clamped);
            Debug.Log($"[AudioManager] Master Volume diubah menjadi {Mathf.RoundToInt(clamped * 100f)}%.");
        }

        public void PlaySfx(AudioClip clip)
        {
            if (_sfxSource == null || clip == null)
            {
                return;
            }

            _sfxSource.PlayOneShot(clip);
        }

        private void HandleLightToggled(bool isGreen)
        {
            PlaySfx(_lightToggleClip);
        }

        private void HandleVehicleHonked(CarController car)
        {
            PlaySfx(_honkClip);
        }

        private void HandleVehicleCrashed(CarController car)
        {
            PlaySfx(_crashClip);
        }

        private void HandleVehiclePatienceExpired(CarController car)
        {
            PlaySfx(_crashClip);
        }

        private void HandleVehicleScored(int points)
        {
            PlaySfx(_scoreClip);
        }

        private void HandleAmbulanceSpawned(CarController ambulance)
        {
            if (_ambulanceSirenClip != null)
            {
                PlaySfx(_ambulanceSirenClip);
                Debug.Log("[AudioManager] Memutar SFX sirine Ambulans pertama kali muncul.");
            }
            else
            {
                Debug.LogWarning("[AudioManager] _ambulanceSirenClip belum diisi di AudioManager.prefab!");
            }
        }
    }
}
