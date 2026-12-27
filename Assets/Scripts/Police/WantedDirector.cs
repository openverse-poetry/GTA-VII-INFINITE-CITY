using UnityEngine;
using System.Collections;

namespace InfiniteCity.Police {
    public sealed class WantedDirector : MonoBehaviour {
        [SerializeField] Transform player;
        [SerializeField] GameObject patrolPrefab;
        [SerializeField] float spawnRadius = 65f, searchInterval = 9f, cooloffSeconds = 28f;
        int wanted; float lastCrime; Coroutine dispatch;
        public int WantedLevel => wanted;
        public void ReportCrime(int severity) {
            wanted = Mathf.Clamp(wanted + Mathf.Max(1, severity), 0, 5);
            lastCrime = Time.time;
            if (dispatch == null) dispatch = StartCoroutine(DispatchLoop());
        }
        public void ReduceHeat(float amount) { wanted = Mathf.Max(0, wanted - Mathf.CeilToInt(amount)); }
        IEnumerator DispatchLoop() {
            while (wanted > 0) {
                if (Time.time - lastCrime > cooloffSeconds) wanted = Mathf.Max(0, wanted - 1);
                if (wanted > 0) SpawnUnit();
                yield return new WaitForSeconds(searchInterval);
            }
            dispatch = null;
        }
        void SpawnUnit() {
            if (!player || !patrolPrefab) return;
            Vector2 offset = Random.insideUnitCircle.normalized * spawnRadius;
            Vector3 position = player.position + new Vector3(offset.x, 0, offset.y);
            if (Physics.Raycast(position + Vector3.up*100f, Vector3.down, out var hit, 150f))
                Instantiate(patrolPrefab, hit.point, Quaternion.LookRotation(player.position-hit.point));
        }
    }
}