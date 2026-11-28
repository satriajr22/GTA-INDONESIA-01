using UnityEngine;

namespace GTAIndonesia.Traffic
{
    /// <summary>Physics-based waypoint traffic driver with obstacle braking and route completion handling.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class TrafficRouteAgent : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float cruiseSpeed = 8f;
        [SerializeField, Min(0.1f)] private float turnSpeed = 4f;
        [SerializeField, Min(0.1f)] private float waypointRadius = 4f;
        [SerializeField, Min(0.1f)] private float obstacleCheckDistance = 9f;
        [SerializeField, Min(0.1f)] private float obstacleRadius = 0.75f;
        [SerializeField, Min(0f)] private float acceleration = 5f;
        private Rigidbody body;
        private TrafficRoute route;
        private int waypointIndex;
        private float currentSpeed;
        private bool routeComplete;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }

        public void Configure(TrafficRoute assignedRoute, int startIndex, float speed)
        {
            route = assignedRoute;
            waypointIndex = Mathf.Max(0, startIndex);
            cruiseSpeed = Mathf.Max(0f, speed);
            routeComplete = route == null || route.Count == 0;
        }

        private void FixedUpdate()
        {
            if (routeComplete || route == null || route.Count == 0) { SetForwardVelocity(0f); return; }
            Transform target = route.GetWaypoint(waypointIndex);
            if (target == null) { SetForwardVelocity(0f); return; }

            Vector3 offset = target.position - body.position;
            offset.y = 0f;
            if (offset.magnitude <= waypointRadius)
            {
                waypointIndex++;
                if (waypointIndex >= route.Count)
                {
                    if (!route.Loop) { routeComplete = true; SetForwardVelocity(0f); return; }
                    waypointIndex = 0;
                }
                target = route.GetWaypoint(waypointIndex);
                if (target == null) return;
                offset = target.position - body.position;
                offset.y = 0f;
            }
            if (offset.sqrMagnitude < 0.001f) return;

            Vector3 direction = offset.normalized;
            Quaternion desired = Quaternion.LookRotation(direction, Vector3.up);
            body.MoveRotation(Quaternion.RotateTowards(body.rotation, desired, turnSpeed * 60f * Time.fixedDeltaTime));
            bool blocked = Physics.SphereCast(body.position + Vector3.up * 0.7f, obstacleRadius,
                transform.forward, out RaycastHit hit, obstacleCheckDistance, ~0, QueryTriggerInteraction.Ignore)
                && hit.rigidbody != body;
            float targetSpeed = blocked ? 0f : cruiseSpeed;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.fixedDeltaTime);
            SetForwardVelocity(currentSpeed);
        }

        private void SetForwardVelocity(float speed)
        {
            Vector3 velocity = transform.forward * speed;
            velocity.y = body.velocity.y;
            body.velocity = velocity;
        }
    }
}
