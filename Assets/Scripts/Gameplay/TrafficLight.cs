using System;
using TrafficChaos.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TrafficChaos.Gameplay
{
    /// <summary>
    /// Mengatur status lampu lalu lintas (Merah/Hijau) melalui klik mouse atau tombol keyboard.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class TrafficLight : MonoBehaviour
    {
        [Header("Visual & State")]
        [SerializeField] private SpriteRenderer _bulbRenderer;
        [SerializeField] private bool _startGreen;
        [SerializeField] private Color _redColor = new Color(0.90f, 0.22f, 0.21f, 1f);
        [SerializeField] private Color _greenColor = new Color(0.26f, 0.63f, 0.28f, 1f);

        [Header("Input Shortcut")]
        [SerializeField] private Key _shortcutKey = Key.None;

        private Collider2D _clickCollider;
        private Camera _mainCamera;

        public bool IsGreen { get; private set; }

        public event Action<bool> OnStateChanged;
        public static event Action<bool> OnAnyLightToggled;

        private void Awake()
        {
            _clickCollider = GetComponent<Collider2D>();
            _mainCamera = Camera.main;

            // Cari child "Bulb" secara otomatis jika belum di-assign di Inspector
            if (_bulbRenderer == null)
            {
                Transform bulbTransform = transform.Find("Bulb");
                if (bulbTransform != null)
                {
                    _bulbRenderer = bulbTransform.GetComponent<SpriteRenderer>();
                }
            }

            SetState(_startGreen, notify: false);
        }

        private void Update()
        {
            if (Time.timeScale <= 0f || !GameManager.CanAcceptGameplayInput)
            {
                return;
            }

            if (WasClickedThisFrame() || WasShortcutPressedThisFrame())
            {
                Toggle();
            }
        }

        public void Toggle()
        {
            SetState(!IsGreen, notify: true);
        }

        public void SetShortcutKey(Key key)
        {
            _shortcutKey = key;
        }

        public void SetState(bool isGreen, bool notify = true)
        {
            IsGreen = isGreen;
            if (_bulbRenderer != null)
            {
                _bulbRenderer.color = IsGreen ? _greenColor : _redColor;
            }

            if (notify)
            {
                Debug.Log($"[TrafficLight] {name} -> {(IsGreen ? "HIJAU (Jalan)" : "MERAH (Stop)")}");
                OnStateChanged?.Invoke(IsGreen);
                OnAnyLightToggled?.Invoke(IsGreen);
            }
        }

        private bool WasClickedThisFrame()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
            {
                return false;
            }

            if (_mainCamera == null)
            {
                _mainCamera = Camera.main;
                if (_mainCamera == null) return false;
            }

            Vector2 screenPos = mouse.position.ReadValue();
            Vector3 worldPos3D = _mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -_mainCamera.transform.position.z));
            return _clickCollider.OverlapPoint(new Vector2(worldPos3D.x, worldPos3D.y));
        }

        private bool WasShortcutPressedThisFrame()
        {
            if (_shortcutKey == Key.None)
            {
                return false;
            }

            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard[_shortcutKey].wasPressedThisFrame;
        }
    }
}
