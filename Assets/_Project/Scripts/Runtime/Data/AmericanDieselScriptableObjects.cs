using UnityEngine;
using AmericanDiesel.Simulation;

namespace AmericanDiesel.Runtime.Data
{
    [CreateAssetMenu(fileName = "TruckPreset", menuName = "American Diesel/Truck Preset Asset", order = 1)]
    public class TruckPresetAsset : ScriptableObject
    {
        public TruckBuildConfig Config = new TruckBuildConfig();
    }

    [CreateAssetMenu(fileName = "VocationalContract", menuName = "American Diesel/Vocational Contract Asset", order = 2)]
    public class VocationalContractAsset : ScriptableObject
    {
        public VocationalContract Contract = new VocationalContract();
    }
}
