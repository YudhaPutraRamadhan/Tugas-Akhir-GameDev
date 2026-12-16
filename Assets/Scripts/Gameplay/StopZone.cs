using UnityEngine;

namespace TrafficChaos.Gameplay
{
    /// <summary>
    /// Trigger garis henti sebelum persimpangan yang menghubungkan kendaraan ke lampu lalu lintas pasangannya.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class StopZone : MonoBehaviour
    {
        [SerializeField] private TrafficLight _trafficLight;

        public bool IsGreen => _trafficLight == null || _trafficLight.IsGreen;

        public void SetTrafficLight(TrafficLight trafficLight)
        {
            _trafficLight = trafficLight;
        }
    }
}
