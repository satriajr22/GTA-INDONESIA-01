using UnityEngine;

namespace GTAIndonesia.Audio
{
    /// <summary>Small central SFX entry point. Assign clips in the Inspector and call PlayUi/PlayAt from gameplay systems.</summary>
    [DisallowMultipleComponent]
    public sealed class AudioFeedbackManager : MonoBehaviour
    {
        public static AudioFeedbackManager Instance { get; private set; }
        [SerializeField, Range(0f, 1f)] private float masterVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float uiVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float worldVolume = 1f;
        private AudioSource uiSource;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            uiSource = gameObject.AddComponent<AudioSource>();
            uiSource.playOnAwake = false;
            uiSource.spatialBlend = 0f;
        }

        public void PlayUi(AudioClip clip, float volume = 1f)
        {
            if (clip == null || uiSource == null) return;
            uiSource.PlayOneShot(clip, Mathf.Clamp01(volume) * uiVolume * masterVolume);
        }

        public void PlayAt(AudioClip clip, Vector3 position, float volume = 1f, float spatialBlend = 1f)
        {
            if (clip == null) return;
            var emitter = new GameObject("One-shot audio: " + clip.name);
            emitter.transform.position = position;
            var source = emitter.AddComponent<AudioSource>();
            source.clip = clip;
            source.playOnAwake = false;
            source.spatialBlend = Mathf.Clamp01(spatialBlend);
            source.volume = Mathf.Clamp01(volume) * worldVolume * masterVolume;
            source.Play();
            Destroy(emitter, clip.length + 0.1f);
        }

        public void SetMasterVolume(float value) { masterVolume = Mathf.Clamp01(value); }
        public void SetUiVolume(float value) { uiVolume = Mathf.Clamp01(value); }
        public void SetWorldVolume(float value) { worldVolume = Mathf.Clamp01(value); }

        private void OnDestroy() { if (Instance == this) Instance = null; }
    }
}
