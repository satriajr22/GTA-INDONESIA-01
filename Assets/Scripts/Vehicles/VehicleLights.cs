using UnityEngine;

namespace GTAIndonesia.Vehicles
{
    /// <summary>Assign headlamp and tail-lamp objects; optionally link to the scene day/night cycle.</summary>
    public sealed class VehicleLights : MonoBehaviour
    {
        [SerializeField] private GameObject[] headlamps;
        [SerializeField] private GameObject[] taillamps;
        [SerializeField] private GTAIndonesia.World.DayNightCycle dayNightCycle;
        [SerializeField] private bool automaticNightLights = true;
        [SerializeField] private KeyCode toggleKey = KeyCode.L;
        private bool manuallyEnabled;

        private void Update()
        {
            if (Input.GetKeyDown(toggleKey)) manuallyEnabled = !manuallyEnabled;
            bool enabledNow = manuallyEnabled || (automaticNightLights && dayNightCycle != null && dayNightCycle.IsNight);
            SetObjects(headlamps, enabledNow);
            SetObjects(taillamps, enabledNow);
        }

        private static void SetObjects(GameObject[] objects, bool state)
        {
            if (objects == null) return;
            foreach (var item in objects)
                if (item != null && item.activeSelf != state) item.SetActive(state);
        }
    }
}
