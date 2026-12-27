using UnityEngine;
namespace InfiniteCity.UI {
 public sealed class WorldMarker:MonoBehaviour {
  [SerializeField] private Transform target; [SerializeField] private Camera viewCamera; [SerializeField] private RectTransform marker; [SerializeField] private Vector2 edgePadding=new Vector2(32,32);
  private void LateUpdate(){if(target==null||viewCamera==null||marker==null)return;Vector3 p=viewCamera.WorldToScreenPoint(target.position);if(p.z<0)p.x=Screen.width-p.x; p.x=Mathf.Clamp(p.x,edgePadding.x,Screen.width-edgePadding.x);p.y=Mathf.Clamp(p.y,edgePadding.y,Screen.height-edgePadding.y);marker.position=p;}
 }
}