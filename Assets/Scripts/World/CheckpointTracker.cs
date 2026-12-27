using System; using UnityEngine;
namespace InfiniteCity.World {
 public sealed class CheckpointTracker:MonoBehaviour {
  public Checkpoint Current {get;private set;} public event Action<Checkpoint> Activated;
  private void OnTriggerEnter(Collider other){var cp=other.GetComponent<Checkpoint>();if(cp==null)cp=other.GetComponentInParent<Checkpoint>();if(cp==null||cp==Current)return;Current=cp;Activated?.Invoke(cp);}
  public void Respawn(Transform actor){if(actor==null||Current==null)return;actor.SetPositionAndRotation(Current.SpawnPosition,Current.SpawnRotation);}
 }
}