using System.Collections.Generic;
using UnityEngine;

namespace TrafficChaos.Gameplay
{
    public enum VehicleType
    {
        Motorcycle,
        Car,
        Truck
    }

    /// <summary>
    /// Mengendalikan pergerakan kendaraan mengikuti waypoint, berhenti di lampu merah, dan menjaga jarak antrean.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class CarController : MonoBehaviour
    {
        [Header("Vehicle Settings")]
        [SerializeField] private VehicleType _vehicleType = VehicleType.Car;
        [SerializeField] private float _moveSpeed = 3.5f;
        [SerializeField] private float _turnSpeed = 12f;
        [SerializeField] private float _waypointReachThreshold = 0.15f;

        [Header("Queue & Stop Detection")]
        [SerializeField] private float _frontSensorDistance = 0.85f;
        [SerializeField] private float _sensorWidth = 0.35f;
        [SerializeField] private TrafficRoute _assignedRoute;

        private Rigidbody2D _rb;
        private BoxCollider2D _bodyCollider;
        private ContactFilter2D _vehicleFilter;
        private readonly RaycastHit2D[] _hitBuffer = new RaycastHit2D[4];

        private IReadOnlyList<Transform> _waypoints;
        private int _currentWaypointIndex;
        private StopZone _activeStopZone;
        private bool _isStopped;

        public VehicleType Type => _vehicleType;
        public bool IsWaitingAtStopOrQueue => _isStopped;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _bodyCollider = GetComponent<BoxCollider2D>();

            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;

            // Hanya deteksi collider non-trigger agar sensor antrean mengabaikan StopZone/TrafficLight
            _vehicleFilter = new ContactFilter2D
            {
                useTriggers = false
            };

            if (_assignedRoute != null)
            {
                AssignRoute(_assignedRoute);
            }
        }

        public void AssignRoute(TrafficRoute route)
        {
            _assignedRoute = route;
            if (route == null)
            {
                _waypoints = null;
                return;
            }

            if (route.Waypoints.Count == 0)
            {
                route.CollectChildWaypoints();
            }

            _waypoints = route.Waypoints;
            _currentWaypointIndex = 0;
        }

        private void FixedUpdate()
        {
            if (ShouldStopForRedLight() || IsVehicleAhead())
            {
                _isStopped = true;
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            _isStopped = false;
            MoveAlongWaypoints();
        }

        private void MoveAlongWaypoints()
        {
            if (_waypoints == null || _currentWaypointIndex >= _waypoints.Count)
            {
                _rb.linearVelocity = (Vector2)transform.right * _moveSpeed;
                return;
            }

            Vector2 currentPos = _rb.position;
            Vector2 targetPos = _waypoints[_currentWaypointIndex].position;
            Vector2 toTarget = targetPos - currentPos;

            if (toTarget.sqrMagnitude <= _waypointReachThreshold * _waypointReachThreshold)
            {
                _currentWaypointIndex++;
                if (_currentWaypointIndex >= _waypoints.Count)
                {
                    _rb.linearVelocity = (Vector2)transform.right * _moveSpeed;
                    return;
                }

                targetPos = _waypoints[_currentWaypointIndex].position;
                toTarget = targetPos - currentPos;
            }

            Vector2 moveDir = toTarget.normalized;
            float targetAngle = Mathf.Atan2(moveDir.y, moveDir.x) * Mathf.Rad2Deg;
            float smoothedAngle = Mathf.LerpAngle(_rb.rotation, targetAngle, _turnSpeed * Time.fixedDeltaTime);

            _rb.MoveRotation(smoothedAngle);
            _rb.linearVelocity = moveDir * _moveSpeed;
        }

        private bool ShouldStopForRedLight()
        {
            return _activeStopZone != null && !_activeStopZone.IsGreen;
        }

        private bool IsVehicleAhead()
        {
            // Ukur dari tepi moncong depan kendaraan agar panjang Truk vs Motor tetap aman
            float halfLength = (_bodyCollider.size.x * Mathf.Abs(transform.localScale.x)) * 0.5f;
            Vector2 forward = transform.right;
            Vector2 sensorOrigin = _rb.position + forward * (halfLength + 0.05f);
            Vector2 boxSize = new Vector2(0.08f, _sensorWidth);

            int hitCount = Physics2D.BoxCast(
                sensorOrigin,
                boxSize,
                _rb.rotation,
                forward,
                _vehicleFilter,
                _hitBuffer,
                _frontSensorDistance
            );

            for (int i = 0; i < hitCount; i++)
            {
                Collider2D hitCollider = _hitBuffer[i].collider;
                if (hitCollider == null || hitCollider == _bodyCollider)
                {
                    continue;
                }

                if (hitCollider.TryGetComponent<CarController>(out CarController otherCar))
                {
                    // Hanya antre di belakang kendaraan yang searah (hindari berhenti karena mobil berlawanan arah)
                    if (Vector2.Dot(forward, otherCar.transform.right) > 0.35f)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<StopZone>(out StopZone stopZone))
            {
                _activeStopZone = stopZone;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (_activeStopZone != null && other.TryGetComponent<StopZone>(out StopZone stopZone) && stopZone == _activeStopZone)
            {
                _activeStopZone = null;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (_bodyCollider == null)
            {
                _bodyCollider = GetComponent<BoxCollider2D>();
            }

            if (_bodyCollider == null)
            {
                return;
            }

            float halfLength = (_bodyCollider.size.x * Mathf.Abs(transform.localScale.x)) * 0.5f;
            Vector3 start = transform.position + transform.right * (halfLength + 0.05f);
            Vector3 end = start + transform.right * _frontSensorDistance;

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(start, end);
        }
    }
}
