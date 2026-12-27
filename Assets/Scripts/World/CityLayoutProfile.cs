using UnityEngine;

namespace InfiniteCity.World
{
    [CreateAssetMenu(menuName = "Infinite City/World/City Layout Profile", fileName = "CityLayoutProfile")]
    public sealed class CityLayoutProfile : ScriptableObject
    {
        [Header("Grid")]
        [Min(1)] public int blocksX = 8;
        [Min(1)] public int blocksZ = 8;
        [Min(20f)] public float blockSize = 110f;
        [Min(8f)] public float roadWidth = 18f;
        [Min(1f)] public float sidewalkWidth = 3f;
        [Min(1)] public int seed = 73191;

        [Header("Buildings")]
        [Min(0)] public int minBuildingsPerBlock = 3;
        [Min(1)] public int maxBuildingsPerBlock = 8;
        [Min(8f)] public float minBuildingHeight = 8f;
        [Min(8f)] public float maxBuildingHeight = 72f;
        [Min(8f)] public float minFootprint = 10f;
        [Min(8f)] public float maxFootprint = 28f;
        [Range(0.05f, 0.9f)] public float parcelFill = 0.62f;

        [Header("Street furniture")]
        public bool createStreetLights = true;
        [Min(5f)] public float streetLightSpacing = 32f;
        public bool createParkedCars = false;
        [Range(0f, 1f)] public float parkedCarChance = 0.18f;

        public void ValidateValues()
        {
            blocksX = Mathf.Max(1, blocksX);
            blocksZ = Mathf.Max(1, blocksZ);
            maxBuildingsPerBlock = Mathf.Max(minBuildingsPerBlock, maxBuildingsPerBlock);
            maxBuildingHeight = Mathf.Max(minBuildingHeight, maxBuildingHeight);
            maxFootprint = Mathf.Max(minFootprint, maxFootprint);
            roadWidth = Mathf.Max(8f, roadWidth);
            sidewalkWidth = Mathf.Max(1f, sidewalkWidth);
        }
    }
}
