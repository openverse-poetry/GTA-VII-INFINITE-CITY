using System; using UnityEngine;
namespace InfiniteCity.World {
 public sealed class DistrictTracker:MonoBehaviour {
  [SerializeField] private Transform player; private DistrictVolume current; public event Action<DistrictVolume> DistrictChanged; public DistrictVolume Current=>current;
  private void OnTriggerEnter(Collider other){if(!other.TryGetComponent(out DistrictVolume district))district=other.GetComponentInParent<DistrictVolume>();if(district==null||district==current)return;current=district;DistrictChanged?.Invoke(current);}
  private void OnTriggerExit(Collider other){var district=other.GetComponent<DistrictVolume>();if(district==null)district=other.GetComponentInParent<DistrictVolume>();if(district==current){current=null;DistrictChanged?.Invoke(null);}}
  private void OnDrawGizmosSelected(){if(player!=null)Gizmos.DrawWireSphere(player.position,1f);}
 }
}