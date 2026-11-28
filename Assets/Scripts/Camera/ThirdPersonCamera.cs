using UnityEngine;

namespace GTAIndonesia
{
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private float distance = 5f;
        [SerializeField] private float height = 1.7f;
        [SerializeField] private float sensitivity = 0.12f;
        [SerializeField] private float followSharpness = 12f;
        private Transform target;
        private float yaw;
        private float pitch = 14f;

        public void SetTarget(Transform value) { target = value; yaw = value.eulerAngles.y; }
        public void SetSensitivity(float value) { sensitivity = Mathf.Clamp(value, 0.03f, 0.5f); }

        private void LateUpdate()
        {
            if (target == null) return;
            Vector2 look = MobileControls.Instance != null ? MobileControls.Instance.CameraDelta : Vector2.zero;
            if (Application.isEditor || !Application.isMobilePlatform)
                look = new Vector2(Input.GetAxis("Mouse X"), -Input.GetAxis("Mouse Y")) * 8f;
            yaw += look.x * sensitivity;
            pitch = Mathf.Clamp(pitch - look.y * sensitivity, -10f, 55f);
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focus = target.position + Vector3.up * height;
            Vector3 desired = focus - rotation * Vector3.forward * distance;
            if (Physics.SphereCast(focus, 0.22f, (desired - focus).normalized, out RaycastHit hit, distance, ~0, QueryTriggerInteraction.Ignore))
                desired = focus - (desired - focus).normalized * Mathf.Max(0.4f, hit.distance - 0.12f);
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-followSharpness * Time.deltaTime));
            transform.rotation = rotation;
        }
    }
}
