using UnityEngine;

namespace GTAIndonesia.Traffic
{
    [DisallowMultipleComponent]
    public sealed class VehicleTrafficAgent : MonoBehaviour
    {
        [SerializeField] private float cruiseSpeed = 7f;
        [SerializeField] private float stopDistance = 5f;
        [SerializeField] private float laneOffset = 2.5f;
        [SerializeField] private float turnSpeed = 3f;
        [SerializeField] private float obstacleCheckDistance = 8f;

        private Rigidbody body;
        private Vector3 waypoint;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            waypoint = transform.position + transform.forward * 30f;
        }

        public void SetWaypoint(Vector3 target)
        {
            waypoint = target;
        }

        private void FixedUpdate()
        {
            Vector3 toWaypoint = waypoint - transform.position;
            toWaypoint.y = 0f;
            if (toWaypoint.magnitude < 4f)
            {
                waypoint = -waypoint * 0.95f;
                waypoint.y = transform.position.y;
                toWaypoint = waypoint - transform.position;
            }

            bool blocked = Physics.SphereCast(transform.position + Vector3.up * 0.7f,
                0.7f, transform.forward, out RaycastHit hit,
                obstacleCheckDistance, ~0, QueryTriggerInteraction.Ignore);

            bool stopForObstacle = blocked && hit.rigidbody != body;
            Vector3 desiredDirection = (toWaypoint.normalized + transform.right * laneOffset * 0.01f).normalized;
            Quaternion desiredRotation = Quaternion.LookRotation(desiredDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, desiredRotation,
                turnSpeed * 60f * Time.fixedDeltaTime);

            float targetSpeed = stopForObstacle ? 0f : cruiseSpeed;
            Vector3 velocity = transform.forward * targetSpeed;
            velocity.y = body.velocity.y;
            body.velocity = velocity;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, waypoint);
            Gizmos.DrawSphere(waypoint, 0.5f);
        }
    }
}
