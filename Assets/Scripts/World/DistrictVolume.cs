using UnityEngine;
namespace InfiniteCity.World {
 [RequireComponent(typeof(BoxCollider))] public sealed class DistrictVolume:MonoBehaviour {
  [SerializeField] private string districtId="downtown"; [SerializeField] private string displayName="Downtown"; [SerializeField,Min(0)] private int population=12000; [SerializeField] private Color debugColor=Color.cyan;
  public string Id=>districtId; public string DisplayName=>displayName; public int Population=>population;
  private void Reset(){GetComponent<BoxCollider>().isTrigger=true;}
  private void OnDrawGizmos(){var c=GetComponent<BoxCollider>();if(c==null)return;Gizmos.color=debugColor;Gizmos.matrix=transform.localToWorldMatrix;Gizmos.DrawWireCube(c.center,c.size);}
 }
}