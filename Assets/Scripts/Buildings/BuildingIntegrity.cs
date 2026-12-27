using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace InfiniteCity.Buildings
{
    [DisallowMultipleComponent]
    public sealed class BuildingIntegrity : MonoBehaviour
    {
        [SerializeField] List<BuildingDamagePart> structuralParts = new List<BuildingDamagePart>();
        [SerializeField, Range(0.1f, 1f)] float collapseThreshold = 0.55f;
        [SerializeField] UnityEvent onStructuralCollapse;
        bool collapsed;

        public bool IsCollapsed => collapsed;

        public void EvaluateIntegrity()
        {
            if (collapsed || structuralParts.Count == 0) return;
            int lost = 0;
            foreach (var part in structuralParts)
                if (!part || part.IsDestroyed) lost++;
            if ((float)lost / structuralParts.Count < collapseThreshold) return;
            collapsed = true;
            onStructuralCollapse?.Invoke();
        }
    }
}