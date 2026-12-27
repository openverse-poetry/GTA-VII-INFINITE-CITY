using UnityEngine;
namespace InfiniteCity.World {
 public sealed class Checkpoint:MonoBehaviour {
  [SerializeField] private string checkpointId; [SerializeField] private Transform spawnPoint; public string Id=>checkpointId; public Vector3 SpawnPosition=>spawnPoint!=null?spawnPoint.position:transform.position; public Quaternion SpawnRotation=>spawnPoint!=null?spawnPoint.rotation:transform.rotation;
  private void OnValidate(){if(string.IsNullOrWhiteSpace(checkpointId))checkpointId=name.ToLowerInvariant().Replace(" ","-");}
  private void OnDrawGizmos(){Gizmos.color=Color.green;Gizmos.DrawWireSphere(SpawnPosition,.7f);Gizmos.DrawRay(SpawnPosition,SpawnRotation*Vector3.forward*2);}
 }
}