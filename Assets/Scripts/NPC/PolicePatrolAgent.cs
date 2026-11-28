using UnityEngine;

namespace GTAIndonesia.NPC
{
    [RequireComponent(typeof(PedestrianAgent))]
    public sealed class PolicePatrolAgent : MonoBehaviour
    {
        [SerializeField] private float patrolRadius = 35f;
        [SerializeField] private float chaseDistance = 28f;
        [SerializeField] private float chaseSpeedMultiplier = 1.65f;

        private PedestrianAgent pedestrian;
        private Transform target;

        private void Awake() => pedestrian = GetComponent<PedestrianAgent>();

        private void Update()
        {
            if (target == null)
            {
                var player = FindObjectOfType<PlayerController>();
                if (player != null)
                {
                    float distance = Vector3.Distance(transform.position, player.transform.position);
                    if (distance < 12f) target = player.transform;
                }
                pedestrian.SetWaypoint(transform.position + (Vector3)(Random.insideUnitCircle * patrolRadius));
            }
            else
            {
                pedestrian.SetWaypoint(target.position);
            }

            if (target != null && Vector3.Distance(transform.position, target.position) > chaseDistance)
                target = null;
        }
    }
}
