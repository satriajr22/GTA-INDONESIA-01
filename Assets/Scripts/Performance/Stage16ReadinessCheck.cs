using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GTAIndonesia.Performance
{
    /// <summary>Runtime integration checklist that reports missing gameplay components after scene startup.</summary>
    public sealed class Stage16ReadinessCheck : MonoBehaviour
    {
        [SerializeField] private bool runOnStart = true;
        [SerializeField] private bool showOnScreen;
        private readonly List<string> findings = new List<string>();
        private GUIStyle style;
        public IReadOnlyList<string> Findings => findings;

        private IEnumerator Start()
        {
            if (!runOnStart) yield break;
            // Let other scene Start methods and runtime bootstrap objects initialize first.
            yield return null;
            RunCheck();
        }

        [ContextMenu("Run Stage 16 Readiness Check")]
        public void RunCheck()
        {
            findings.Clear();
            Check<PlayerController>("PlayerController", true);
            Check<ThirdPersonCamera>("ThirdPersonCamera", true);
            Check<MobileControls>("MobileControls", false);
            Check<Economy.EconomySystem>("EconomySystem", false);
            Check<Police.WantedSystem>("WantedSystem", false);
            Check<Missions.MissionSystem>("MissionSystem", false);
            Check<SaveSystem.SaveGameManager>("SaveGameManager", false);
            Check<UI.Stage12HUD>("Stage12HUD", false);
            Check<Settings.GameSettingsManager>("GameSettingsManager", false);
            Check<Audio.AudioFeedbackManager>("AudioFeedbackManager", false);

            bool hasErrors = false;
            foreach (string finding in findings)
            {
                if (finding.StartsWith("ERROR:")) hasErrors = true;
                Debug.LogWarning("[Stage 16] " + finding, this);
            }
            if (!hasErrors) Debug.Log("[Stage 16] Required gameplay components found. Optional systems are listed as warnings when absent.", this);
        }

        private void Check<T>(string name, bool required) where T : Object
        {
            if (FindObjectOfType<T>() != null) return;
            string message = (required ? "ERROR: " : "OPTIONAL: ") + name + " was not found in the active scene.";
            findings.Add(message);
        }

        private void OnGUI()
        {
            if (!showOnScreen || findings.Count == 0) return;
            if (style == null) style = new GUIStyle(GUI.skin.label) { fontSize = 13, wordWrap = true, normal = { textColor = Color.white } };
            const float width = 420f;
            float height = Mathf.Min(180f, 24f + findings.Count * 22f);
            GUI.color = new Color(0f, 0f, 0f, 0.8f);
            GUI.Box(new Rect(16f, Screen.height - height - 58f, width, height), GUIContent.none);
            GUI.color = Color.white;
            GUILayout.BeginArea(new Rect(26f, Screen.height - height - 52f, width - 20f, height - 10f));
            foreach (string finding in findings) GUILayout.Label(finding, style);
            GUILayout.EndArea();
        }
    }
}
