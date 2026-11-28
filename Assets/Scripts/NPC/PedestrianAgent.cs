using UnityEngine;

namespace GTAIndonesia.NPC
{
    [DisallowMultipleComponent]
    public sealed class PedestrianAgent : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 1.2f;
        [SerializeField] private float turnSpeed = 5f;
        [SerializeField] private float waypointRadius = 2f;

        private CharacterController motor;
        private Vector3 waypoint;

        private void Awake()
        {
            motor = GetComponent<CharacterController>();
            if (motor == null) motor = gameObject.AddComponent<CharacterController>();
            motor.height = 1.8f;
            motor.radius = 0.28f;
            motor.center = new Vector3(0f, 0.9f, 0f);
            PickWaypoint();
        }

        public void SetWaypoint(Vector3 position)
        {
            waypoint = position;
        }

        private void Update()
        {
            Vector3 offset = waypoint - transform.position;
            offset.y = 0f;
            if (offset.magnitude < waypointRadius)
            {
                PickWaypoint();
                offset = waypoint - transform.position;
            }

            if (offset.sqrMagnitude > 0.01f)
            {
                Vector3 direction = offset.normalized;
                Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation,
                    turnSpeed * Time.deltaTime);
                motor.Move(direction * walkSpeed * Time.deltaTime);
            }

            if (!motor.isGrounded)
                motor.Move(Vector3.down * 20f * Time.deltaTime);
        }

        private void PickWaypoint()
        {
            Vector2 random = Random.insideUnitCircle * 18f;
            waypoint = transform.position + new Vector3(random.x, 0f, random.y);
        }
    }
}
