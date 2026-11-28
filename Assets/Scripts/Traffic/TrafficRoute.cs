using UnityEngine;

namespace GTAIndonesia.Traffic
{
    /// <summary>Ordered waypoint path for ambient traffic. Assign waypoint Transforms in travel order.</summary>
    public sealed class TrafficRoute : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private bool loop = true;
        public int Count => waypoints != null ? waypoints.Length : 0;
        public bool Loop => loop;
        public Transform GetWaypoint(int index)
        {
            if (waypoints == null || waypoints.Length == 0) return null;
            if (loop) index = (index % waypoints.Length + waypoints.Length) % waypoints.Length;
            else index = Mathf.Clamp(index, 0, waypoints.Length - 1);
            return waypoints[index];
        }

        private void OnDrawGizmos()
        {
            if (waypoints == null || waypoints.Length < 2) return;
            Gizmos.color = new Color(1f, 0.65f, 0.1f, 0.8f);
            for (int i = 0; i < waypoints.Length - 1; i++)
                if (waypoints[i] != null && waypoints[i + 1] != null)
                    Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
            if (loop && waypoints[0] != null && waypoints[waypoints.Length - 1] != null)
                Gizmos.DrawLine(waypoints[waypoints.Length - 1].position, waypoints[0].position);
        }
    }
}
