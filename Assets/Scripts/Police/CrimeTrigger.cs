using UnityEngine;

namespace GTAIndonesia.Police
{
    /// <summary>Attach to actions or objects that should raise the wanted level when triggered.</summary>
    public sealed class CrimeTrigger : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float severity = 20f;
        [SerializeField] private bool triggerOnce = true;
        private bool triggered;

        public void ReportCrime()
        {
            if (triggerOnce && triggered) return;
            triggered = true;
            WantedSystem.Instance?.ReportCrime(severity);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<GTAIndonesia.PlayerController>() != null) ReportCrime();
        }
    }
}
