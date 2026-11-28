using UnityEngine;

namespace GTAIndonesia.Police
{
    /// <summary>Simple wanted-level HUD; creates its label at runtime.</summary>
    public sealed class WantedLevelHUD : MonoBehaviour
    {
        private GUIStyle style;
        private void OnGUI()
        {
            if (WantedSystem.Instance == null || WantedSystem.Instance.WantedLevel <= 0) return;
            if (style == null) style = new GUIStyle(GUI.skin.label) { fontSize = 30, fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperRight };
            int level = WantedSystem.Instance.WantedLevel;
            string stars = new string('★', level) + new string('☆', 5 - level);
            GUI.color = new Color(1f, 0.8f, 0.1f);
            GUI.Label(new Rect(Screen.width - 260f, 20f, 240f, 45f), stars, style);
            GUI.color = Color.white;
        }
    }
}
