using UnityEngine;

namespace GTAIndonesia
{
    public sealed class WantedLevelSystem : MonoBehaviour
    {
        [SerializeField, Range(0, 5)] private int wantedLevel;
        [SerializeField] private float chaseRadius = 45f;

        public int WantedLevel => wantedLevel;

        public void AddWanted(int amount)
        {
            wantedLevel = Mathf.Clamp(wantedLevel + amount, 0, 5);
        }

        public void ClearWanted()
        {
            wantedLevel = 0;
        }

        private void Update()
        {
            if (wantedLevel <= 0) return;

            foreach (var police in FindObjectsOfType<NPC.PolicePatrolAgent>())
            {
                float distance = Vector3.Distance(police.transform.position, transform.position);
                if (distance < chaseRadius)
                    police.GetComponent<NPC.PolicePatrolAgent>().GetComponent<PedestrianAgent>()
                        .SetWaypoint(transform.position);
            }
        }
    }
}
