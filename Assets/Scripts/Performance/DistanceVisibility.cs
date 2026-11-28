using UnityEngine;

namespace GTAIndonesia.Performance
{
    /// <summary>Disables assigned renderers outside a camera distance to reduce rendering work.</summary>
    public sealed class DistanceVisibility : MonoBehaviour
    {
        [SerializeField] private Renderer[] targetRenderers;
        [SerializeField, Min(1f)] private float visibleDistance = 100f;
        [SerializeField] private Transform observer;
        [SerializeField] private float checkInterval = 0.25f;
        private float nextCheck;
        private bool visible;

        private void Awake()
        {
            if (targetRenderers == null || targetRenderers.Length == 0)
                targetRenderers = GetComponentsInChildren<Renderer>(true);
        }

        private void Update()
        {
            if (Time.time < nextCheck) return;
            nextCheck = Time.time + Mathf.Max(0.05f, checkInterval);
            Transform viewpoint = observer != null ? observer : Camera.main != null ? Camera.main.transform : null;
            if (viewpoint == null) return;
            bool shouldBeVisible = (viewpoint.position - transform.position).sqrMagnitude <= visibleDistance * visibleDistance;
            if (visible == shouldBeVisible) return;
            visible = shouldBeVisible;
            if (targetRenderers == null) return;
            foreach (var item in targetRenderers)
                if (item != null) item.enabled = visible;
        }

        private void OnDisable()
        {
            if (targetRenderers == null) return;
            foreach (var item in targetRenderers)
                if (item != null) item.enabled = true;
        }
    }
}
