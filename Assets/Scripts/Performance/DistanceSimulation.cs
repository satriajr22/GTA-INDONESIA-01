using UnityEngine;

namespace GTAIndonesia.Performance
{
    /// <summary>Optional distance-based simulation throttling for explicitly assigned nonessential behaviours.</summary>
    public sealed class DistanceSimulation : MonoBehaviour
    {
        [SerializeField] private Behaviour[] targetBehaviours;
        [SerializeField] private Transform observer;
        [SerializeField, Min(1f)] private float activeDistance = 110f;
        [SerializeField, Min(0.05f)] private float checkInterval = 0.5f;
        [SerializeField] private bool keepActiveWhenNoObserver = true;
        private float nextCheck;
        private bool isActive = true;

        private void Awake()
        {
            if (targetBehaviours == null || targetBehaviours.Length == 0)
            {
                var all = GetComponents<Behaviour>();
                var list = new System.Collections.Generic.List<Behaviour>();
                foreach (var behaviour in all)
                    if (behaviour != this) list.Add(behaviour);
                targetBehaviours = list.ToArray();
            }
        }

        private void Update()
        {
            if (Time.time < nextCheck) return;
            nextCheck = Time.time + Mathf.Max(0.05f, checkInterval);
            Transform view = observer != null ? observer : Camera.main != null ? Camera.main.transform : null;
            if (view == null)
            {
                SetActiveState(keepActiveWhenNoObserver);
                return;
            }
            bool shouldRun = (view.position - transform.position).sqrMagnitude <= activeDistance * activeDistance;
            SetActiveState(shouldRun);
        }

        private void SetActiveState(bool value)
        {
            if (isActive == value) return;
            isActive = value;
            if (targetBehaviours == null) return;
            foreach (var behaviour in targetBehaviours)
                if (behaviour != null && behaviour != this) behaviour.enabled = value;
        }

        private void OnDisable() { SetActiveState(true); }
    }
}
