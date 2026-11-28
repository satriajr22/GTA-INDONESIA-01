using UnityEngine;

namespace GTAIndonesia.Missions
{
    /// <summary>Mission HUD showing the active objective, distance, and completion notice.</summary>
    [DisallowMultipleComponent]
    public sealed class MissionHUD : MonoBehaviour
    {
        [SerializeField] private MissionSystem missionSystem;
        [SerializeField] private Transform player;
        [SerializeField] private float completionMessageSeconds = 3f;
        private string completionMessage;
        private float completionUntil;
        private GUIStyle titleStyle, bodyStyle;

        private void Awake()
        {
            if (missionSystem == null) missionSystem = FindObjectOfType<MissionSystem>();
            if (player == null)
            {
                var controller = FindObjectOfType<PlayerController>();
                if (controller != null) player = controller.transform;
            }
        }

        private void OnEnable()
        {
            if (missionSystem == null) missionSystem = FindObjectOfType<MissionSystem>();
            if (missionSystem != null) missionSystem.MissionCompleted += OnMissionCompleted;
        }

        private void OnDisable()
        {
            if (missionSystem != null) missionSystem.MissionCompleted -= OnMissionCompleted;
        }

        private void OnMissionCompleted(MissionDefinition mission)
        {
            completionMessage = "Misi selesai: " + mission.title + "  +Rp" + mission.reward;
            completionUntil = Time.time + completionMessageSeconds;
        }

        private void OnGUI()
        {
            if (titleStyle == null)
            {
                titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
                bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true, normal = { textColor = Color.white } };
            }
            var mission = missionSystem != null ? missionSystem.ActiveMission : null;
            if (mission != null && !missionSystem.IsCompleted)
            {
                float distance = player != null ? Vector3.Distance(player.position, mission.objectivePosition) : 0f;
                GUI.color = new Color(0f, 0f, 0f, 0.72f);
                GUI.Box(new Rect(16f, 16f, 320f, 104f), GUIContent.none);
                GUI.color = Color.white;
                GUI.Label(new Rect(28f, 22f, 296f, 28f), mission.title, titleStyle);
                GUI.Label(new Rect(28f, 52f, 296f, 40f), mission.description, bodyStyle);
                GUI.Label(new Rect(28f, 88f, 296f, 24f), "Checkpoint: " + Mathf.RoundToInt(distance) + " m", bodyStyle);
            }
            if (!string.IsNullOrEmpty(completionMessage) && Time.time < completionUntil)
            {
                GUI.color = new Color(0.15f, 0.55f, 0.2f, 0.9f);
                GUI.Box(new Rect(Screen.width * 0.5f - 190f, 36f, 380f, 48f), completionMessage);
                GUI.color = Color.white;
            }
        }
    }
}
