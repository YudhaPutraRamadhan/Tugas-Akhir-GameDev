using System.Collections.Generic;
using UnityEngine;

namespace TrafficChaos.Gameplay
{
    public enum TurnIntent
    {
        Straight,
        Left,
        Right
    }

    /// <summary>
    /// Menyimpan daftar titik Waypoint dari anak-anak GameObject rute agar kendaraan dapat berbelok dan memutari bundaran.
    /// </summary>
    public class TrafficRoute : MonoBehaviour
    {
        [SerializeField] private TurnIntent _turnIntent = TurnIntent.Straight;
        [SerializeField] private Color _gizmoColor = new Color(0.2f, 0.85f, 1f, 0.8f);
        [SerializeField] private List<Transform> _waypoints = new List<Transform>();

        public TurnIntent Intent => _turnIntent;
        public IReadOnlyList<Transform> Waypoints => _waypoints;

        private void Awake()
        {
            if (_waypoints.Count == 0)
            {
                CollectChildWaypoints();
            }
        }

        public void SetTurnIntent(TurnIntent intent)
        {
            _turnIntent = intent;
        }

        /// <summary>
        /// Mengisi daftar waypoint secara otomatis dari seluruh child object berurutan.
        /// </summary>
        public void CollectChildWaypoints()
        {
            _waypoints.Clear();
            for (int i = 0; i < transform.childCount; i++)
            {
                _waypoints.Add(transform.GetChild(i));
            }
        }

        private void OnDrawGizmos()
        {
            if (transform.childCount < 2)
            {
                return;
            }

            Gizmos.color = _gizmoColor;
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform current = transform.GetChild(i);
                Gizmos.DrawSphere(current.position, 0.1f);
                if (i + 1 < transform.childCount)
                {
                    Gizmos.DrawLine(current.position, transform.GetChild(i + 1).position);
                }
            }
        }
    }
}
