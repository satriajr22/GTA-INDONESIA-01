using UnityEngine;

namespace GTAIndonesia.Audio
{
    /// <summary>Plays configurable footstep sounds while a CharacterController is moving on the ground.</summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class FootstepAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip[] footstepClips;
        [SerializeField, Min(0.1f)] private float walkInterval = 0.52f;
        [SerializeField, Min(0.1f)] private float runInterval = 0.34f;
        [SerializeField, Min(0f)] private float minimumSpeed = 0.2f;
        [SerializeField, Range(0f, 1f)] private float volume = 0.7f;
        [SerializeField] private float runSpeed = 5f;
        private CharacterController controller;
        private AudioSource source;
        private float nextStep;
        private int lastClip = -1;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 1f;
        }

        private void Update()
        {
            if (controller == null || footstepClips == null || footstepClips.Length == 0 || !controller.isGrounded) return;
            Vector3 velocity = controller.velocity;
            velocity.y = 0f;
            if (velocity.magnitude < minimumSpeed || Time.time < nextStep) return;

            AudioClip clip = PickClip();
            if (clip == null) return;
            source.PlayOneShot(clip, volume);
            bool running = velocity.magnitude >= runSpeed;
            nextStep = Time.time + (running ? runInterval : walkInterval);
        }

        private AudioClip PickClip()
        {
            if (footstepClips.Length == 1) return footstepClips[0];
            int index = Random.Range(0, footstepClips.Length);
            if (index == lastClip) index = (index + 1) % footstepClips.Length;
            lastClip = index;
            return footstepClips[index];
        }
    }
}
