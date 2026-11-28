using UnityEngine;

namespace GTAIndonesia
{
    public sealed partial class GameBootstrap : MonoBehaviour
    {
        private void BuildStage2Vehicles()
        {
            if (FindObjectOfType<VehicleFactory>() == null)
            {
                var factoryObject = new GameObject("Vehicle System");
                var factory = factoryObject.AddComponent<VehicleFactory>();
                factory.BuildVehicles();
            }
        }

        [ContextMenu("Build Stage 2 Vehicles")]
        public void BuildStage2() => BuildStage2Vehicles();
    }
}
