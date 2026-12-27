using UnityEngine;

namespace InfiniteCity.Buildings
{
    [CreateAssetMenu(menuName = "Infinite City/Buildings/Building Archetype", fileName = "BuildingArchetype")]
    public sealed class BuildingArchetype : ScriptableObject
    {
        public string archetypeId = "residential_small";
        public string displayName = "Small Residence";
        [Min(1)] public int floors = 2;
        [Min(1)] public int roomsPerFloor = 4;
        [Min(1)] public int structuralSegments = 12;
        [Min(1)] public int interiorPropBudget = 40;
        [Min(0)] public int searchableContainers = 5;
        [Min(0)] public int residentSlots = 2;
        public bool hasBasement;
        public bool hasRoofAccess = true;
        public bool defaultLocked;
        [Range(0f, 1f)] public float reinforcedDoorChance = 0.08f;
    }
}