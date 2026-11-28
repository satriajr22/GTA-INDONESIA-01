using UnityEngine;

namespace GTAIndonesia
{
    /// <summary>Landscape touch controls shared by on-foot and vehicle gameplay.</summary>
    public sealed class MobileControls : MonoBehaviour
    {
        public static MobileControls Instance { get; private set; }
        public Vector2 Move { get; private set; }
        public Vector2 CameraDelta { get; private set; }
        public bool SprintHeld { get; private set; }
        public float Throttle { get; private set; }
        public float Brake { get; private set; }
        public bool HandBrake { get; private set; }

        private int moveFinger = -1, lookFinger = -1;
        private Vector2 moveOrigin, moveCurrent;
        private bool jumpPressed, enterExitPressed, interactPressed;
        private Rect jumpRect, sprintRect, throttleRect, brakeRect, handBrakeRect, enterExitRect, interactRect;
        private const float StickRadius = 68f;

        private void Awake() { Instance = this; }
        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Update()
        {
            CameraDelta = Vector2.zero;
            jumpPressed = false;
            enterExitPressed = false;
            interactPressed = false;
            SprintHeld = false;
            Throttle = 0f; Brake = 0f; HandBrake = false;
            if (!Application.isMobilePlatform && !Application.isEditor) return;

            float w = Screen.width, h = Screen.height;
            jumpRect = new Rect(w - 118f, h - 205f, 92f, 78f);
            sprintRect = new Rect(w - 225f, h - 116f, 115f, 66f);
            throttleRect = new Rect(w - 130f, h - 320f, 100f, 100f);
            brakeRect = new Rect(w - 245f, h - 205f, 95f, 78f);
            handBrakeRect = new Rect(w - 245f, h - 116f, 115f, 66f);
            enterExitRect = new Rect(w - 365f, h - 116f, 110f, 66f);
            interactRect = new Rect(w - 365f, h - 205f, 110f, 78f);

            if (!Application.isMobilePlatform)
            {
                Move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
                SprintHeld = Input.GetKey(KeyCode.LeftShift);
                jumpPressed = Input.GetKeyDown(KeyCode.Space);
                enterExitPressed = Input.GetKeyDown(KeyCode.E);
                interactPressed = Input.GetKeyDown(KeyCode.F);
                Throttle = Mathf.Clamp01(Input.GetAxisRaw("Vertical"));
                Brake = Mathf.Clamp01(-Input.GetAxisRaw("Vertical"));
                HandBrake = Input.GetKey(KeyCode.Space);
                return;
            }

            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);
                Vector2 p = t.position;
                Vector2 guiP = new Vector2(p.x, h - p.y);
                bool ended = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
                if (t.phase == TouchPhase.Began)
                {
                    if (p.x < w * 0.48f && p.y < h * 0.68f && moveFinger < 0)
                    { moveFinger = t.fingerId; moveOrigin = p; moveCurrent = p; }
                    else if (p.x >= w * 0.48f && !jumpRect.Contains(guiP) && !sprintRect.Contains(guiP) &&
                        !throttleRect.Contains(guiP) && !brakeRect.Contains(guiP) && !handBrakeRect.Contains(guiP) &&
                        !enterExitRect.Contains(guiP) && !interactRect.Contains(guiP) && lookFinger < 0)
                        lookFinger = t.fingerId;
                    if (enterExitRect.Contains(guiP)) enterExitPressed = true;
                    if (jumpRect.Contains(guiP)) jumpPressed = true;
                    if (interactRect.Contains(guiP)) interactPressed = true;
                }
                if (t.fingerId == moveFinger)
                {
                    if (ended) moveFinger = -1; else moveCurrent = p;
                }
                if (t.fingerId == lookFinger)
                {
                    if (t.phase == TouchPhase.Moved) CameraDelta += t.deltaPosition;
                    if (ended) lookFinger = -1;
                }
                if (!ended)
                {
                    if (sprintRect.Contains(guiP)) SprintHeld = true;
                    if (throttleRect.Contains(guiP)) Throttle = 1f;
                    if (brakeRect.Contains(guiP)) Brake = 1f;
                    if (handBrakeRect.Contains(guiP)) HandBrake = true;
                }
            }
            Vector2 offset = Vector2.ClampMagnitude((moveCurrent - moveOrigin) / StickRadius, 1f);
            Move = moveFinger < 0 ? Vector2.zero : offset;
        }

        public static bool ConsumeJump()
        {
            if (Instance == null || !Instance.jumpPressed) return false;
            Instance.jumpPressed = false; return true;
        }

        public bool ConsumeEnterExit()
        {
            if (!enterExitPressed) return false;
            enterExitPressed = false; return true;
        }

        public bool ConsumeInteract()
        {
            if (!interactPressed) return false;
            interactPressed = false; return true;
        }

        private void OnGUI()
        {
            if (!Application.isMobilePlatform) return;
            float h = Screen.height;
            GUI.color = new Color(1f, 1f, 1f, 0.65f);
            Vector2 center = moveFinger >= 0 ? new Vector2(moveOrigin.x, h - moveOrigin.y) : new Vector2(115f, h - 115f);
            GUI.Box(new Rect(center.x - StickRadius, center.y - StickRadius, StickRadius * 2f, StickRadius * 2f), "MOVE");
            Vector2 knob = moveFinger >= 0 ? new Vector2(moveCurrent.x, h - moveCurrent.y) : center;
            GUI.Box(new Rect(knob.x - 26f, knob.y - 26f, 52f, 52f), "");
            GUI.Box(jumpRect, "JUMP"); GUI.Box(sprintRect, "SPRINT");
            GUI.Box(throttleRect, "GAS"); GUI.Box(brakeRect, "BRAKE");
            GUI.Box(handBrakeRect, "HANDBRAKE"); GUI.Box(enterExitRect, "ENTER / EXIT");
            GUI.Box(interactRect, "INTERACT");
            GUI.color = Color.white;
        }
    }
}
