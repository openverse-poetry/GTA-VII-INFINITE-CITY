using System;
using System.Collections.Generic;
using UnityEngine;

namespace InfiniteCity.Buildings
{
    [Serializable]
    public sealed class InteriorRoom
    {
        public string roomId;
        public string displayName;
        public Transform entryPoint;
        public List<GameObject> contents = new List<GameObject>();
        [Range(0f, 1f)] public float searchChance = 0.65f;
        public bool searched;
    }

    [DisallowMultipleComponent]
    public sealed class BuildingInterior : MonoBehaviour
    {
        [SerializeField] string buildingId;
        [SerializeField] string buildingType = "Residential";
        [SerializeField] Transform interiorRoot;
        [SerializeField] List<InteriorRoom> rooms = new List<InteriorRoom>();
        [SerializeField] bool generateContentsOnFirstEntry = true;
        bool initialized;

        public string BuildingId => buildingId;
        public string BuildingType => buildingType;
        public IReadOnlyList<InteriorRoom> Rooms => rooms;

        public void Enter()
        {
            if (initialized) return;
            initialized = true;
            if (interiorRoot) interiorRoot.gameObject.SetActive(true);
            if (generateContentsOnFirstEntry) PopulateAuthoredContents();
        }

        public void Exit()
        {
            // Interior remains persistent; streaming can deactivate it when no player is nearby.
        }

        public bool SearchRoom(string roomId, out List<GameObject> found)
        {
            found = new List<GameObject>();
            var room = rooms.Find(r => r != null && r.roomId == roomId);
            if (room == null || room.searched) return false;
            room.searched = true;
            foreach (var item in room.contents)
                if (item && item.activeInHierarchy) found.Add(item);
            return true;
        }

        private void PopulateAuthoredContents()
        {
            // Deliberately uses authored room objects; procedural loot tables are supplied per building archetype.
            foreach (var room in rooms)
                if (room != null)
                    foreach (var item in room.contents)
                        if (item) item.SetActive(true);
        }
    }
}