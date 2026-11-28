using UnityEngine;

namespace GTAIndonesia.World
{
    /// <summary>Finds nearby service points and offers keyboard and touch interaction.</summary>
    [DisallowMultipleComponent]
    public sealed class WorldInteraction : MonoBehaviour
    {
        [SerializeField, Min(0.5f)] private float interactionRadius = 3f;
        [SerializeField] private KeyCode interactKey = KeyCode.F;
        [SerializeField] private float scanInterval = 0.2f;
        private WorldServicePoint nearby;
        private float nextScan;
        private string status;
        private float statusUntil;

        private void Update()
        {
            if (Time.time >= nextScan)
            {
                nextScan = Time.time + Mathf.Max(0.05f, scanInterval);
                FindNearestService();
            }

            bool interact = Input.GetKeyDown(interactKey);
            if (GTAIndonesia.MobileControls.Instance != null)
                interact |= GTAIndonesia.MobileControls.Instance.ConsumeInteract();
            if (nearby != null && interact)
            {
                bool success = nearby.Interact(gameObject);
                status = success ? nearby.DisplayName + ": berhasil" : nearby.DisplayName + ": gagal (cek jarak, uang, atau kendaraan)";
                statusUntil = Time.time + 2.5f;
            }
        }

        private void FindNearestService()
        {
            nearby = null;
            float bestDistance = interactionRadius * interactionRadius;
            foreach (var service in FindObjectsOfType<WorldServicePoint>())
            {
                if (service == null) continue;
                float distance = (service.transform.position - transform.position).sqrMagnitude;
                if (distance < bestDistance) { bestDistance = distance; nearby = service; }
            }
        }

        private void OnGUI()
        {
            if (nearby != null)
            {
                GUI.color = Color.white;
                string inputHint = Application.isMobilePlatform ? "[INTERACT]" : "[F]";
                GUI.Box(new Rect(Screen.width * 0.5f - 150f, Screen.height - 105f, 300f, 36f),
                    nearby.DisplayName + " — " + nearby.Prompt + " " + inputHint);
            }
            if (!string.IsNullOrEmpty(status) && Time.time < statusUntil)
                GUI.Box(new Rect(Screen.width * 0.5f - 180f, Screen.height - 150f, 360f, 36f), status);
        }
    }
}
