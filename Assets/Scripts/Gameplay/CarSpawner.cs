using System;
using System.Collections;
using System.Collections.Generic;
using TrafficChaos.Core;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TrafficChaos.Gameplay
{
    [Serializable]
    public class SpawnLane
    {
        public string laneName;
        public Transform spawnPoint;
        public TrafficRoute[] routes;
    }

    /// <summary>
    /// Memunculkan variasi kendaraan (Motor, Mobil, Truk, serta Ambulans Prioritas) secara berkala menggunakan Coroutine.
    /// </summary>
    public class CarSpawner : MonoBehaviour
    {
        [Header("Spawn Timing")]
        [SerializeField] private bool _waitForGameManagerStart = true;
        [SerializeField] private float _initialSpawnDelay = 0.8f;
        [SerializeField] private float _startSpawnInterval = 2.0f;
        [SerializeField] private float _minSpawnInterval = 0.85f;
        [SerializeField] private float _intervalDecreasePerMinute = 0.6f;

        [Header("Rush Hour & Priority Ambulance")]
        [SerializeField] private float _rushHourIntervalMultiplier = 0.68f;
        [SerializeField] private float _rushHourMinInterval = 0.55f;
        [SerializeField] private float _ambulanceCooldownSeconds = 22f;

        [Header("Spawn Clearance")]
        [SerializeField] private Vector2 _spawnCheckSize = new Vector2(1.6f, 0.7f);

        [Header("Prefabs & Lanes")]
        [SerializeField] private GameObject[] _vehiclePrefabs;
        [SerializeField] private List<SpawnLane> _spawnLanes = new List<SpawnLane>();

        private Coroutine _spawnCoroutine;
        private GameManager _linkedGameManager;
        private float _elapsedPlayTime;
        private float _ambulanceTimer;
        private bool _isRushHour;
        private bool _isSpawningActive = true;

        private void Start()
        {
            if (_waitForGameManagerStart)
            {
                _linkedGameManager = FindAnyObjectByType<GameManager>();
                if (_linkedGameManager != null)
                {
                    _linkedGameManager.OnRushHourStarted += HandleRushHourStarted;

                    if (!_linkedGameManager.HasStarted)
                    {
                        _linkedGameManager.OnGameplayStarted += StartSpawning;
                        Debug.Log($"[CarSpawner] {name} menunggu countdown selesai...");
                        return;
                    }

                    if (_linkedGameManager.IsRushHour)
                    {
                        _isRushHour = true;
                    }
                }
            }

            StartSpawning();
        }

        private void OnDisable()
        {
            if (_linkedGameManager != null)
            {
                _linkedGameManager.OnGameplayStarted -= StartSpawning;
                _linkedGameManager.OnRushHourStarted -= HandleRushHourStarted;
                _linkedGameManager = null;
            }

            StopSpawning();
        }

        public void StartSpawning()
        {
            if (_spawnCoroutine != null)
            {
                return;
            }

            if (_vehiclePrefabs == null || _vehiclePrefabs.Length == 0)
            {
                Debug.LogWarning("[CarSpawner] Daftar _vehiclePrefabs kosong! Pastikan prefab Motor/Mobil/Truk sudah diisi di Inspector.");
                return;
            }

            if (_spawnLanes == null || _spawnLanes.Count == 0)
            {
                Debug.LogWarning("[CarSpawner] Daftar _spawnLanes kosong! Tidak ada jalur spawn.");
                return;
            }

            Debug.Log($"[CarSpawner] Mulai spawn di {name} ({_vehiclePrefabs.Length} prefab dasar, {_spawnLanes.Count} jalur).");
            _isSpawningActive = true;
            _spawnCoroutine = StartCoroutine(SpawnLoopRoutine());
        }

        public void StopSpawning()
        {
            _isSpawningActive = false;
            if (_spawnCoroutine != null)
            {
                StopCoroutine(_spawnCoroutine);
                _spawnCoroutine = null;
            }
        }

        private void HandleRushHourStarted()
        {
            _isRushHour = true;
            Debug.Log("[CarSpawner] Memasuki fase Jam Sibuk! Interval spawn dipercepat.");
        }

        private IEnumerator SpawnLoopRoutine()
        {
            yield return new WaitForSeconds(_initialSpawnDelay);

            while (_isSpawningActive)
            {
                bool spawnAmbulance = _ambulanceTimer >= _ambulanceCooldownSeconds;
                if (SpawnVehicle(spawnAmbulance) && spawnAmbulance)
                {
                    _ambulanceTimer = 0f;
                }

                float currentInterval = Mathf.Max(
                    _minSpawnInterval,
                    _startSpawnInterval - (_elapsedPlayTime / 60f) * _intervalDecreasePerMinute
                );

                if (_isRushHour)
                {
                    currentInterval = Mathf.Max(_rushHourMinInterval, currentInterval * _rushHourIntervalMultiplier);
                }

                yield return new WaitForSeconds(currentInterval);
                _elapsedPlayTime += currentInterval;
                _ambulanceTimer += currentInterval;
            }
        }

        private bool SpawnVehicle(bool asAmbulance)
        {
            GameObject prefab = asAmbulance ? PickAmbulanceBasePrefab() : _vehiclePrefabs[Random.Range(0, _vehiclePrefabs.Length)];
            if (prefab == null)
            {
                Debug.LogWarning("[CarSpawner] Ada slot _vehiclePrefabs yang null!");
                return false;
            }

            // Acak urutan jalur agar saat satu jalur penuh, kendaraan bisa spawn di jalur lain
            int startIndex = Random.Range(0, _spawnLanes.Count);
            for (int offset = 0; offset < _spawnLanes.Count; offset++)
            {
                SpawnLane lane = _spawnLanes[(startIndex + offset) % _spawnLanes.Count];
                if (lane.spawnPoint == null || lane.routes == null || lane.routes.Length == 0)
                {
                    continue;
                }

                if (!IsSpawnPointClear(lane.spawnPoint))
                {
                    continue;
                }

                TrafficRoute chosenRoute = lane.routes[Random.Range(0, lane.routes.Length)];
                if (chosenRoute == null)
                {
                    continue;
                }

                GameObject spawnedObj = Instantiate(prefab, lane.spawnPoint.position, lane.spawnPoint.rotation);
                CarController car = spawnedObj.GetComponent<CarController>();
                if (car != null)
                {
                    if (asAmbulance)
                    {
                        car.ActivateAmbulanceMode();
                        Debug.Log($"[CarSpawner] AMBULANS PRIORITAS muncul di jalur '{lane.laneName}' -> Rute '{chosenRoute.name}'!");
                    }
                    else
                    {
                        Debug.Log($"[CarSpawner] Spawn {prefab.name} di jalur '{lane.laneName}' -> Rute '{chosenRoute.name}'.");
                    }

                    car.AssignRoute(chosenRoute);
                }

                return true;
            }

            Debug.Log("[CarSpawner] Semua titik spawn sedang padat, menunda spawn siklus ini.");
            return false;
        }

        private GameObject PickAmbulanceBasePrefab()
        {
            for (int i = 0; i < _vehiclePrefabs.Length; i++)
            {
                if (_vehiclePrefabs[i] != null && _vehiclePrefabs[i].TryGetComponent<CarController>(out CarController car) && car.Type == VehicleType.Car)
                {
                    return _vehiclePrefabs[i];
                }
            }

            return _vehiclePrefabs[0];
        }

        private bool IsSpawnPointClear(Transform spawnPoint)
        {
            Collider2D[] hits = Physics2D.OverlapBoxAll(spawnPoint.position, _spawnCheckSize, spawnPoint.eulerAngles.z);
            foreach (Collider2D hit in hits)
            {
                if (!hit.isTrigger && hit.GetComponent<CarController>() != null)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
