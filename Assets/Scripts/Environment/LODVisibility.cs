using UnityEngine;
namespace InfiniteCity.Environment {
 public sealed class LODVisibility:MonoBehaviour {
  [SerializeField] private Renderer[] renderers; [SerializeField,Min(1)] private float visibleDistance=150; [SerializeField] private Transform viewer;
  private void LateUpdate(){if(viewer==null&&Camera.main!=null)viewer=Camera.main.transform;if(viewer==null)return;bool visible=(viewer.position-transform.position).sqrMagnitude<=visibleDistance*visibleDistance;foreach(var r in renderers)if(r!=null&&r.enabled!=visible)r.enabled=visible;}
 }
}