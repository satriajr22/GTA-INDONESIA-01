using UnityEngine;

namespace GTAIndonesia.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleController : MonoBehaviour
    {
        [Header("Wheels")]
        [SerializeField] private WheelCollider[] driveWheels;
        [SerializeField] private WheelCollider[] steerWheels;
        [SerializeField] private Transform[] wheelVisuals;

        [Header("Vehicle")]
        [SerializeField] private float motorTorque = 900f;
        [SerializeField] private float brakeTorque = 1400f;
        [SerializeField] private float handBrakeTorque = 2600f;
        [SerializeField] private float maxSteerAngle = 32f;

        private Rigidbody body;
        private bool occupied;
        private Transform currentDriver;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass = new Vector3(0f, -0.55f, 0f);
        }

        public void Configure(WheelCollider[] drive, WheelCollider[] steer, Transform[] visuals)
        {
            driveWheels = drive;
            steerWheels = steer;
            wheelVisuals = visuals;
        }

        private void FixedUpdate()
        {
            if (!occupied) return;

            float throttle = 0f;
            float brake = 0f;
            float steer = 0f;

            if (Application.isMobilePlatform)
            {
                Vector2 move = MobileControls.Instance != null ? MobileControls.Instance.Move : Vector2.zero;
                throttle = MobileControls.Instance != null ? Mathf.Clamp01(MobileControls.Instance.Throttle) : 0f;
                brake = MobileControls.Instance != null ? Mathf.Clamp01(MobileControls.Instance.Brake) : 0f;
                steer = move.x;
            }
            else
            {
                throttle = Mathf.Max(0f, Input.GetAxisRaw("Vertical"));
                brake = Mathf.Max(0f, -Input.GetAxisRaw("Vertical"));
                steer = Input.GetAxisRaw("Horizontal");
            }

            foreach (var wheel in driveWheels)
            {
                wheel.motorTorque = motorTorque * throttle;
                wheel.brakeTorque = brakeTorque * brake;
            }

            foreach (var wheel in steerWheels)
                wheel.steerAngle = maxSteerAngle * steer;

            bool handBrake = Application.isMobilePlatform
                ? (MobileControls.Instance != null && MobileControls.Instance.HandBrake)
                : Input.GetKey(KeyCode.Space);

            foreach (var wheel in driveWheels)
                if (handBrake) wheel.brakeTorque = Mathf.Max(wheel.brakeTorque, handBrakeTorque);

            UpdateWheelVisuals();
        }

        private void UpdateWheelVisuals()
        {
            if (wheelVisuals == null) return;
            var colliders = new WheelCollider[0];
            if (driveWheels != null)
            {
                colliders = new WheelCollider[driveWheels.Length + (steerWheels?.Length ?? 0)];
                driveWheels.CopyTo(colliders, 0);
                if (steerWheels != null) steerWheels.CopyTo(colliders, driveWheels.Length);
            }

            for (int i = 0; i < wheelVisuals.Length && i < colliders.Length; i++)
            {
                colliders[i].GetWorldPose(out Vector3 position, out Quaternion rotation);
                wheelVisuals[i].SetPositionAndRotation(position, rotation);
            }
        }

        public bool TryEnter(Transform driver)
        {
            if (occupied) return false;
            occupied = true;
            currentDriver = driver;
            driver.gameObject.SetActive(false);
            return true;
        }

        public bool TryExit()
        {
            if (!occupied || currentDriver == null) return false;
            occupied = false;
            currentDriver.gameObject.SetActive(true);
            currentDriver.position = transform.TransformPoint(2.2f, 0f, 0f);
            currentDriver = null;
            return true;
        }

        public bool IsOccupied => occupied;
    }
}
