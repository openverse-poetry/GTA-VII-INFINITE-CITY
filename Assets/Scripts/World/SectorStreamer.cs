using UnityEngine;
using System.Collections.Generic;

namespace InfiniteCity.World {
    public sealed class SectorStreamer : MonoBehaviour {
        [System.Serializable] public class Sector { public Vector2Int coordinate; public GameObject root; }
        [SerializeField] Transform focus;
        [SerializeField] int radius = 2, unloadRadius = 3;
        [SerializeField] float sectorSize = 256f;
        [SerializeField] Sector[] sectors;
        readonly HashSet<Vector2Int> active = new HashSet<Vector2Int>();
        void Update() {
            if (!focus || sectors == null) return;
            Vector2Int center = new Vector2Int(Mathf.RoundToInt(focus.position.x/sectorSize), Mathf.RoundToInt(focus.position.z/sectorSize));
            foreach (var sector in sectors) {
                int distance = Mathf.Max(Mathf.Abs(sector.coordinate.x-center.x), Mathf.Abs(sector.coordinate.y-center.y));
                bool shouldLoad = distance <= radius;
                if (sector.root && sector.root.activeSelf != shouldLoad) sector.root.SetActive(shouldLoad);
                if (shouldLoad) active.Add(sector.coordinate); else if (distance > unloadRadius) active.Remove(sector.coordinate);
            }
        }
        public int ActiveSectorCount => active.Count;
    }
}