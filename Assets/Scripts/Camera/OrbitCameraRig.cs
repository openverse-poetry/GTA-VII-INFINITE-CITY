using UnityEngine;
namespace InfiniteCity.Camera {
 public sealed class OrbitCameraRig:MonoBehaviour {
  [SerializeField] private Transform target; [SerializeField] private Vector3 offset=new Vector3(0,2,0); [SerializeField,Min(0)] private float distance=5f,sensitivity=3f,followSpeed=12f; [SerializeField] private Vector2 pitchLimits=new Vector2(-25,70); private float yaw,pitch=15;
  private void LateUpdate(){if(target==null)return; if(Cursor.lockState==CursorLockMode.Locked){yaw+=Input.GetAxis("Mouse X")*sensitivity;pitch-=Input.GetAxis("Mouse Y")*sensitivity;pitch=Mathf.Clamp(pitch,pitchLimits.x,pitchLimits.y);} Quaternion rotation=Quaternion.Euler(pitch,yaw,0); Vector3 focus=target.position+offset; Vector3 desired=focus+rotation*new Vector3(0,0,-distance); transform.position=Vector3.Lerp(transform.position,desired,followSpeed*Time.deltaTime);transform.rotation=Quaternion.LookRotation(focus-transform.position,Vector3.up);}
  public void SetTarget(Transform value){target=value;}
 }
}