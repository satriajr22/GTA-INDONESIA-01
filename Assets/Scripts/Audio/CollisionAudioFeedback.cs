using UnityEngine;

namespace GTAIndonesia.Audio
{
    /// <summary>Plays impact audio when collisions exceed the configured velocity threshold.</summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class CollisionAudioFeedback : MonoBehaviour
    {
        [SerializeField] private AudioClip[] impactClips;
        [SerializeField, Min(0f)] private float minimumImpactSpeed = 4f;
        [SerializeField, Min(0.05f)] private float cooldown = 0.35f;
        [SerializeField, Range(0f, 1f)] private float volume = 0.8f;
        [SerializeField] private float maxVolumeSpeed = 20f;
        private AudioSource source;
        private float nextImpactTime;
        private int lastClip = -1;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (Time.time < nextImpactTime || impactClips == null || impactClips.Length == 0) return;
            float speed = collision.relativeVelocity.magnitude;
            if (speed < minimumImpactSpeed) return;
            AudioClip clip = PickClip();
            if (clip == null) return;
            float intensity = Mathf.InverseLerp(minimumImpactSpeed, Mathf.Max(minimumImpactSpeed + 0.1f, maxVolumeSpeed), speed);
            source.PlayOneShot(clip, volume * Mathf.Lerp(0.25f, 1f, intensity));
            nextImpactTime = Time.time + cooldown;
        }

        private AudioClip PickClip()
        {
            if (impactClips.Length == 1) return impactClips[0];
            int index = Random.Range(0, impactClips.Length);
            if (index == lastClip) index = (index + 1) % impactClips.Length;
            lastClip = index;
            return impactClips[index];
        }
    }
}
