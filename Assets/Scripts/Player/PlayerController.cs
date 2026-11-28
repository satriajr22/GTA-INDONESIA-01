using UnityEngine;

namespace GTAIndonesia
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 4f;
        [SerializeField] private float sprintSpeed = 7f;
        [SerializeField] private float turnSpeed = 12f;
        [SerializeField] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -22f;

        private CharacterController motor;
        private float verticalSpeed;
        private void Awake() => motor = GetComponent<CharacterController>();

        private void Update()
        {
            Vector2 input = MobileControls.Instance != null ? MobileControls.Instance.Move : Vector2.zero;
            if (Application.isEditor || !Application.isMobilePlatform)
                input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            input = Vector2.ClampMagnitude(input, 1f);
            var view = Camera.main != null ? Camera.main.transform : transform;
            Vector3 forward = Vector3.ProjectOnPlane(view.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(view.right, Vector3.up).normalized;
            Vector3 direction = forward * input.y + right * input.x;
            if (direction.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);

            bool sprint = MobileControls.Instance != null && MobileControls.Instance.SprintHeld;
            float speed = sprint ? sprintSpeed : walkSpeed;
            if (motor.isGrounded)
            {
                if (verticalSpeed < 0f) verticalSpeed = -2f;
                if (MobileControls.ConsumeJump()) verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
            verticalSpeed += gravity * Time.deltaTime;
            motor.Move((direction * speed + Vector3.up * verticalSpeed) * Time.deltaTime);
        }
    }
}
