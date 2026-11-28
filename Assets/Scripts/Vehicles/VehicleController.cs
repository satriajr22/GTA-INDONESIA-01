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
        [Header("Driving")]
        [SerializeField] private float motorTorque = 900f;
        [SerializeField] private float brakeTorque = 1400f;
        [SerializeField] private float handBrakeTorque = 2600f;
        [SerializeField] private float maxSteerAngle = 32f;
        [SerializeField] private float maxSpeedKph = 140f;
        [SerializeField] private Transform exitPoint;
        [SerializeField] private AudioSource engineAudio;
        [Header("Damage")]
        [SerializeField] private VehicleDamage damage;

        private Rigidbody body;
        private bool occupied;
        private bool engineRunning;
        private Transform currentDriver;
        public bool IsOccupied => occupied;
        public bool EngineRunning => engineRunning;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass = new Vector3(0f, -0.55f, 0f);
            if (damage == null) damage = GetComponent<VehicleDamage>();
        }

        public void Configure(WheelCollider[] drive, WheelCollider[] steer, Transform[] visuals)
        {
            driveWheels = drive; steerWheels = steer; wheelVisuals = visuals;
        }

        private void Update()
        {
            if (!occupied) return;
            bool exitRequest = Input.GetKeyDown(KeyCode.E);
            if (MobileControls.Instance != null) exitRequest |= MobileControls.Instance.ConsumeEnterExit();
            if (exitRequest) TryExit();
            if (engineAudio != null)
            {
                float speed = body.velocity.magnitude;
                engineAudio.pitch = engineRunning ? Mathf.Lerp(0.8f, 1.6f, speed / Mathf.Max(1f, maxSpeedKph / 3.6f)) : 0.5f;
                if (engineRunning && !engineAudio.isPlaying) engineAudio.Play();
                if (!engineRunning && engineAudio.isPlaying) engineAudio.Stop();
            }
        }

        private void FixedUpdate()
        {
            if (!occupied) return;
            float throttle = 0f, brake = 0f, steer = 0f;
            bool handBrake;
            if (Application.isMobilePlatform)
            {
                var controls = MobileControls.Instance;
                throttle = controls != null ? controls.Throttle : 0f;
                brake = controls != null ? controls.Brake : 0f;
                steer = controls != null ? controls.Move.x : 0f;
                handBrake = controls != null && controls.HandBrake;
            }
            else
            {
                float vertical = Input.GetAxisRaw("Vertical");
                throttle = vertical;
                brake = Mathf.Clamp01(-vertical);
                steer = Input.GetAxisRaw("Horizontal");
                handBrake = Input.GetKey(KeyCode.Space);
            }

            bool canDrive = engineRunning && (damage == null || !damage.IsDisabled);
            float speedKph = body.velocity.magnitude * 3.6f;
            float speedFactor = speedKph >= maxSpeedKph && throttle > 0f ? 0f : 1f;
            if (driveWheels != null)
                foreach (var wheel in driveWheels)
                {
                    if (wheel == null) continue;
                    wheel.motorTorque = canDrive ? motorTorque * throttle * speedFactor : 0f;
                    wheel.brakeTorque = brakeTorque * brake;
                    if (handBrake) wheel.brakeTorque = Mathf.Max(wheel.brakeTorque, handBrakeTorque);
                }
            if (steerWheels != null)
                foreach (var wheel in steerWheels)
                    if (wheel != null) wheel.steerAngle = maxSteerAngle * Mathf.Clamp(steer, -1f, 1f);
            UpdateWheelVisuals();
        }

        private void UpdateWheelVisuals()
        {
            if (wheelVisuals == null || driveWheels == null) return;
            int count = Mathf.Min(wheelVisuals.Length, driveWheels.Length);
            for (int i = 0; i < count; i++)
                if (driveWheels[i] != null && wheelVisuals[i] != null)
                {
                    driveWheels[i].GetWorldPose(out Vector3 position, out Quaternion rotation);
                    wheelVisuals[i].SetPositionAndRotation(position, rotation);
                }
        }

        public bool TryEnter(Transform driver)
        {
            if (occupied || driver == null) return false;
            occupied = true; currentDriver = driver; engineRunning = true;
            driver.gameObject.SetActive(false);
            var orbit = Camera.main != null ? Camera.main.GetComponent<GTAIndonesia.ThirdPersonCamera>() : null;
            orbit?.SetTarget(transform);
            return true;
        }

        public bool TryExit()
        {
            if (!occupied || currentDriver == null) return false;
            Transform driver = currentDriver;
            occupied = false; engineRunning = false;
            Vector3 position = exitPoint != null ? exitPoint.position : transform.TransformPoint(2.2f, 0f, 0f);
            driver.position = position;
            driver.gameObject.SetActive(true);
            currentDriver = null;
            var orbit = Camera.main != null ? Camera.main.GetComponent<GTAIndonesia.ThirdPersonCamera>() : null;
            orbit?.SetTarget(driver);
            return true;
        }

        public void ToggleEngine() { if (occupied && (damage == null || !damage.IsDisabled)) engineRunning = !engineRunning; }
        public void Repair() { if (damage != null) damage.Repair(); }

        private void OnCollisionEnter(Collision collision)
        {
            if (damage == null || collision.relativeVelocity.magnitude < 5f) return;
            damage.ApplyImpact(collision.relativeVelocity.magnitude, collision.relativeVelocity.magnitude * 0.7f);
        }
    }
}
