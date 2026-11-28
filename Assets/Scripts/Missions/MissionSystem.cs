using System.Collections.Generic;
using UnityEngine;

namespace GTAIndonesia.Missions
{
    [System.Serializable]
    public sealed class MissionDefinition
    {
        public string id;
        public string title;
        [TextArea] public string description;
        public int reward;
        public Vector3 objectivePosition;
        public float objectiveRadius = 4f;
    }

    public sealed class MissionSystem : MonoBehaviour
    {
        [SerializeField] private MissionDefinition[] missions;
        [SerializeField] private int activeIndex = -1;
        [SerializeField] private float checkpointRadius = 3f;
        [SerializeField] private Transform checkpointMarker;
        [SerializeField] private bool autoAdvance = true;
        private bool completed;
        private bool awaitingNext;
        private readonly HashSet<string> completedIds = new HashSet<string>();

        public event System.Action<MissionDefinition> MissionStarted;
        public event System.Action<MissionDefinition> MissionCompleted;
        public MissionDefinition ActiveMission => missions != null && activeIndex >= 0 && activeIndex < missions.Length ? missions[activeIndex] : null;
        public int ActiveIndex => activeIndex;
        public bool IsCompleted => completed;
        public int MissionCount => missions != null ? missions.Length : 0;

        private void Start()
        {
            if (missions == null || missions.Length == 0)
                missions = new[]
                {
                    new MissionDefinition { id = "jakarta_intro", title = "Kenali Kota", description = "Pergi ke checkpoint yang ditandai.", reward = 250, objectivePosition = new Vector3(12f, 0f, 18f) },
                    new MissionDefinition { id = "district_walk", title = "Jelajahi Distrik", description = "Kunjungi area berikutnya.", reward = 400, objectivePosition = new Vector3(-20f, 0f, 40f) }
                };
            if (activeIndex < 0) StartMission(0); else UpdateMarker();
        }

        private void Update()
        {
            if (awaitingNext && autoAdvance)
            {
                awaitingNext = false;
                if (activeIndex + 1 < missions.Length) StartMission(activeIndex + 1);
                return;
            }
            var mission = ActiveMission;
            if (mission == null || completed) return;
            var player = FindObjectOfType<PlayerController>();
            if (player == null) return;
            Vector3 a = player.transform.position; a.y = 0f;
            Vector3 b = mission.objectivePosition; b.y = 0f;
            if (Vector3.Distance(a, b) <= Mathf.Max(checkpointRadius, mission.objectiveRadius)) CompleteMission();
        }

        public void StartMission(int index)
        {
            if (missions == null || index < 0 || index >= missions.Length) return;
            activeIndex = index; completed = false; awaitingNext = false;
            UpdateMarker(); MissionStarted?.Invoke(missions[index]);
        }

        public void CompleteMission()
        {
            if (completed || ActiveMission == null) return;
            completed = true;
            if (!string.IsNullOrEmpty(ActiveMission.id)) completedIds.Add(ActiveMission.id);
            if (ActiveMission.reward > 0) Economy.EconomySystem.Instance?.AddMoney(ActiveMission.reward);
            MissionCompleted?.Invoke(ActiveMission);
            SaveSystem.SaveGameManager.SaveNow();
            if (autoAdvance && activeIndex + 1 < missions.Length) awaitingNext = true;
        }

        public void SetObjective(Vector3 position, float radius = 4f)
        {
            if (ActiveMission == null) return;
            ActiveMission.objectivePosition = position;
            ActiveMission.objectiveRadius = Mathf.Max(0.5f, radius);
            UpdateMarker();
        }

        public string[] GetCompletedMissionIds()
        {
            var result = new string[completedIds.Count]; completedIds.CopyTo(result); return result;
        }

        public void RestoreProgress(int index, bool isCompleted, string[] ids)
        {
            completedIds.Clear();
            if (ids != null) foreach (string id in ids) if (!string.IsNullOrEmpty(id)) completedIds.Add(id);
            if (missions == null || missions.Length == 0) { activeIndex = -1; completed = false; return; }
            activeIndex = Mathf.Clamp(index, 0, missions.Length - 1);
            completed = isCompleted;
            awaitingNext = false;
            UpdateMarker();
        }

        private void UpdateMarker()
        {
            if (checkpointMarker == null) return;
            if (ActiveMission == null) { checkpointMarker.gameObject.SetActive(false); return; }
            checkpointMarker.position = ActiveMission.objectivePosition;
            checkpointMarker.gameObject.SetActive(true);
        }
    }
}
