using System.Collections.Generic;
using UnityEngine;

namespace GTAIndonesia.Police
{
    /// <summary>Dispatches a bounded number of configured patrol prefabs in response to wanted level.</summary>
    public sealed class PoliceDispatchSystem : MonoBehaviour
    {
        [SerializeField] private GameObject officerPrefab;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField, Range(0, 5)] private int maximumOfficers = 5;
        [SerializeField, Min(0.1f)] private float dispatchInterval = 2f;
        [SerializeField] private bool despawnWhenWantedClears = true;
        private readonly List<GameObject> activeOfficers = new List<GameObject>();
        private float nextDispatchTime;
        private int nextSpawnPoint;
        private bool warnedAboutSetup;

        public int ActiveOfficerCount
        {
            get
            {
                RemoveDestroyedOfficers();
                return activeOfficers.Count;
            }
        }

        private void Update()
        {
            RemoveDestroyedOfficers();
            var wanted = WantedSystem.Instance;
            if (wanted == null) return;

            int level = Mathf.Clamp(wanted.WantedLevel, 0, maximumOfficers);
            if (level == 0)
            {
                if (despawnWhenWantedClears) DespawnAll();
                return;
            }

            if (activeOfficers.Count > level)
            {
                int removeCount = activeOfficers.Count - level;
                for (int i = 0; i < removeCount; i++) DespawnLast();
            }
            if (activeOfficers.Count >= level || Time.time < nextDispatchTime) return;
            if (!CanDispatch()) return;

            nextDispatchTime = Time.time + Mathf.Max(0.1f, dispatchInterval);
            DispatchOne();
        }

        private bool CanDispatch()
        {
            if (officerPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
            {
                WarnOnce("Assign an officer prefab and at least one patrol spawn point.");
                return false;
            }
            if (officerPrefab.GetComponentInChildren<PolicePursuitAgent>() == null)
            {
                WarnOnce("The officer prefab must include PolicePursuitAgent and its required PedestrianAgent.");
                return false;
            }
            bool hasPoint = false;
            foreach (var point in spawnPoints) if (point != null) { hasPoint = true; break; }
            if (!hasPoint) WarnOnce("All police spawn point references are empty.");
            return hasPoint;
        }

        private void DispatchOne()
        {
            Transform point = null;
            for (int attempt = 0; attempt < spawnPoints.Length; attempt++)
            {
                int index = (nextSpawnPoint + attempt) % spawnPoints.Length;
                if (spawnPoints[index] != null)
                {
                    point = spawnPoints[index];
                    nextSpawnPoint = (index + 1) % spawnPoints.Length;
                    break;
                }
            }
            if (point == null) return;

            GameObject officer = Instantiate(officerPrefab, point.position, point.rotation);
            officer.name = "Dispatched police " + (activeOfficers.Count + 1);
            activeOfficers.Add(officer);
        }

        private void DespawnLast()
        {
            int last = activeOfficers.Count - 1;
            if (last < 0) return;
            if (activeOfficers[last] != null) Destroy(activeOfficers[last]);
            activeOfficers.RemoveAt(last);
        }

        private void DespawnAll()
        {
            for (int i = activeOfficers.Count - 1; i >= 0; i--)
                if (activeOfficers[i] != null) Destroy(activeOfficers[i]);
            activeOfficers.Clear();
        }

        private void RemoveDestroyedOfficers()
        {
            for (int i = activeOfficers.Count - 1; i >= 0; i--)
                if (activeOfficers[i] == null) activeOfficers.RemoveAt(i);
        }

        private void WarnOnce(string message)
        {
            if (warnedAboutSetup) return;
            warnedAboutSetup = true;
            Debug.LogWarning("[PoliceDispatchSystem] " + message, this);
        }

        private void OnDisable() { DespawnAll(); }
    }
}
