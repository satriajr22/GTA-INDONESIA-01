using UnityEngine;

namespace GTAIndonesia.Police
{
    /// <summary>Detects a wanted player in range and directs the patrol agent to pursue.</summary>
    [RequireComponent(typeof(GTAIndonesia.NPC.PedestrianAgent))]
    public sealed class PolicePursuitAgent : MonoBehaviour
    {
        [SerializeField] private float detectionRadius = 28f;
        [SerializeField] private float arrestDistance = 1.8f;
        [SerializeField] private float patrolRadius = 24f;
        [SerializeField] private float retargetSeconds = 0.5f;
        private GTAIndonesia.NPC.PedestrianAgent agent;
        private Transform player;
        private float nextRetarget;

        private void Awake() { agent = GetComponent<GTAIndonesia.NPC.PedestrianAgent>(); }

        private void Update()
        {
            if (WantedSystem.Instance == null || WantedSystem.Instance.WantedLevel == 0)
            {
                player = null;
                return;
            }
            if (player == null)
            {
                var found = FindObjectOfType<GTAIndonesia.PlayerController>();
                if (found != null) player = found.transform;
            }
            if (player == null) return;

            float distance = Vector3.Distance(transform.position, player.position);
            if (distance > detectionRadius) { player = null; return; }
            if (Time.time >= nextRetarget)
            {
                nextRetarget = Time.time + retargetSeconds;
                agent.SetWaypoint(player.position);
            }
            if (distance <= arrestDistance) ArrestSystem.TryArrest(player);
        }

        public void SetPatrolPoint(Vector3 point) { agent.SetWaypoint(point); }
    }
}
