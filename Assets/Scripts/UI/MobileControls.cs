using UnityEngine;

namespace GTAIndonesia
{
    /// <summary>Minimal landscape touch HUD for the Stage 1 prototype; works without UI packages.</summary>
    public sealed class MobileControls : MonoBehaviour
    {
        public static MobileControls Instance { get; private set; }
        public Vector2 Move { get; private set; }
        public Vector2 CameraDelta { get; private set; }
        public bool SprintHeld { get; private set; }
        private int moveFinger = -1, lookFinger = -1;
        private Vector2 moveOrigin, moveCurrent;
        private bool jumpPressed;
        private Rect jumpRect, sprintRect;
        private const float StickRadius = 68f;

        private void Awake() { Instance = this; }
        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Update()
        {
            CameraDelta = Vector2.zero;
            jumpPressed = false;
            SprintHeld = false;
            if (!Application.isMobilePlatform && !Application.isEditor) return;
            float w = Screen.width, h = Screen.height;
            jumpRect = new Rect(w - 118f, h - 205f, 92f, 78f);
            sprintRect = new Rect(w - 225f, h - 116f, 115f, 66f);
            if (!Application.isMobilePlatform)
            {
                Move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
                SprintHeld = Input.GetKey(KeyCode.LeftShift);
                jumpPressed = Input.GetKeyDown(KeyCode.Space);
                return;
            }
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);
                Vector2 p = t.position;
                Vector2 guiP = new Vector2(p.x, h - p.y);
                if (t.phase == TouchPhase.Began)
                {
                    if (p.x < w * 0.48f && p.y < h * 0.68f && moveFinger < 0)
                    { moveFinger = t.fingerId; moveOrigin = p; moveCurrent = p; }
                    else if (p.x >= w * 0.48f && !jumpRect.Contains(guiP) && !sprintRect.Contains(guiP) && lookFinger < 0)
                        lookFinger = t.fingerId;
                }
                if (t.fingerId == moveFinger)
                {
                    if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) moveFinger = -1;
                    else moveCurrent = p;
                }
                if (t.fingerId == lookFinger)
                {
                    if (t.phase == TouchPhase.Moved) CameraDelta += t.deltaPosition;
                    if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) lookFinger = -1;
                }
                if (t.phase == TouchPhase.Began && jumpRect.Contains(guiP)) jumpPressed = true;
                if (t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled && sprintRect.Contains(guiP)) SprintHeld = true;
            }
            Vector2 offset = Vector2.ClampMagnitude((moveCurrent - moveOrigin) / StickRadius, 1f);
            Move = moveFinger < 0 ? Vector2.zero : offset;
        }

        public static bool ConsumeJump()
        {
            if (Instance == null || !Instance.jumpPressed) return false;
            Instance.jumpPressed = false;
            return true;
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
            GUI.Box(new Rect(jumpRect.x, jumpRect.y, jumpRect.width, jumpRect.height), "JUMP");
            GUI.Box(new Rect(sprintRect.x, sprintRect.y, sprintRect.width, sprintRect.height), "SPRINT");
            GUI.color = Color.white;
        }
    }
}
