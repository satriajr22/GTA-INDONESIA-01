using UnityEngine;

namespace GTAIndonesia.Audio
{
    /// <summary>Optional ambience controller. Assign licensed audio clips in the Inspector.</summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class AmbientAudioController : MonoBehaviour
    {
        [SerializeField] private AudioClip daytimeClip;
        [SerializeField] private AudioClip nighttimeClip;
        [SerializeField] private GTAIndonesia.World.DayNightCycle dayNightCycle;
        [SerializeField, Range(0f, 1f)] private float volume = 0.35f;
        [SerializeField] private float crossFadeSeconds = 2f;
        private AudioSource source;
        private AudioClip activeClip;
        private float nextCheck;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.loop = true;
            source.playOnAwake = false;
            source.volume = volume;
        }

        private void Update()
        {
            if (Time.time < nextCheck) return;
            nextCheck = Time.time + 1f;
            AudioClip wanted = dayNightCycle != null && dayNightCycle.IsNight ? nighttimeClip : daytimeClip;
            if (wanted == activeClip) return;
            activeClip = wanted;
            if (wanted == null) { source.Stop(); source.clip = null; return; }
            source.clip = wanted;
            source.volume = volume;
            source.Play();
        }
    }
}
