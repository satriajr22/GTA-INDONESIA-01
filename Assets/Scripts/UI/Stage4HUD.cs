using UnityEngine;
using UnityEngine.UI;

namespace GTAIndonesia.UI
{
    public sealed class Stage4HUD : MonoBehaviour
    {
        private Text missionText;
        private Text moneyText;
        private MissionSystem missions;

        private void Start()
        {
            missions = FindObjectOfType<MissionSystem>();
            CreateHud();
            if (missions != null)
            {
                missions.MissionStarted += OnMissionStarted;
                missions.MissionCompleted += OnMissionCompleted;
            }
        }

        private void Update()
        {
            if (moneyText != null && Economy.EconomySystem.Instance != null)
                moneyText.text = "Rp " + Economy.EconomySystem.Instance.Money.ToString("N0");
        }

        private void OnDestroy()
        {
            if (missions == null) return;
            missions.MissionStarted -= OnMissionStarted;
            missions.MissionCompleted -= OnMissionCompleted;
        }

        private void CreateHud()
        {
            var canvasObject = new GameObject("Stage4 HUD Canvas");
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();
            missionText = CreateText(canvasObject.transform, "Mission: -", new Vector2(18, -18), 22);
            moneyText = CreateText(canvasObject.transform, "Rp 0", new Vector2(18, -52), 20);
        }

        private static Text CreateText(Transform parent, string value, Vector2 position, int size)
        {
            var go = new GameObject("HUD Label");
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = size;
            text.color = Color.white;
            text.alignment = TextAnchor.UpperLeft;
            var rect = text.rectTransform;
            rect.anchorMin = new Vector2(0, 1); rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1); rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(600, 40);
            return text;
        }

        private void OnMissionStarted(Missions.MissionDefinition mission)
        {
            if (missionText != null) missionText.text = mission.title + " — " + mission.description;
        }

        private void OnMissionCompleted(Missions.MissionDefinition mission)
        {
            if (missionText != null) missionText.text = "Selesai: " + mission.title + " (" + mission.reward + " Rp)";
        }
    }
}
