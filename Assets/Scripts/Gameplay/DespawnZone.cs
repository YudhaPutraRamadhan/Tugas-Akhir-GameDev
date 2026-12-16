using System;
using UnityEngine;

namespace TrafficChaos.Gameplay
{
    /// <summary>
    /// Trigger di ujung jalur keluar untuk menambah skor dan menghapus kendaraan yang lolos dengan selamat.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class DespawnZone : MonoBehaviour
    {
        public static event Action<int> OnAnyVehicleScored;
        public static event Action<CarController> OnAnyVehicleExited;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent<CarController>(out CarController car) || car.IsDisposed)
            {
                return;
            }

            car.MarkExited();
            Debug.Log($"[DespawnZone] {car.name} keluar di {name} (+{car.ScoreValue} Skor Dasar).");
            OnAnyVehicleScored?.Invoke(car.ScoreValue);
            OnAnyVehicleExited?.Invoke(car);
            Destroy(car.gameObject);
        }
    }
}
