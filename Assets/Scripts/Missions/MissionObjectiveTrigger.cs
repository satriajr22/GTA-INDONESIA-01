using UnityEngine;

namespace GTAIndonesia.Missions
{
    /// <summary>Moves the current mission objective to this object's position when activated.</summary>
    public sealed class MissionObjectiveTrigger : MonoBehaviour
    {
        [SerializeField] private MissionSystem missionSystem;
        [SerializeField] private string requiredMissionId;
        [SerializeField] private Vector3 nextObjectiveOffset;
        [SerializeField, Min(0.5f)] private float nextObjectiveRadius = 4f;
        [SerializeField] private bool singleUse = true;
        private bool used;

        private void Awake()
        {
            if (missionSystem == null) missionSystem = FindObjectOfType<MissionSystem>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (used || missionSystem == null || other.GetComponentInParent<PlayerController>() == null) return;
            var mission = missionSystem.ActiveMission;
            if (mission == null || (!string.IsNullOrEmpty(requiredMissionId) && mission.id != requiredMissionId)) return;
            missionSystem.SetObjective(transform.position + nextObjectiveOffset, nextObjectiveRadius);
            if (singleUse) used = true;
        }
    }
}
