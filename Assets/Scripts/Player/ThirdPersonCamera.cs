using UnityEngine;

namespace InfiniteCity.Player
{
    /// <summary>Collision-aware orbit camera for a third-person character controller.</summary>
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 pivotOffset=new Vector3(0,1.55f,0);
        [SerializeField,Min(0.5f)] private float distance=5.5f;
        [SerializeField] private float sensitivity=2.2f;
        [SerializeField] private float minPitch=-25f,maxPitch=65f;
        [SerializeField,Min(0.01f)] private float smoothTime=.06f;
        [SerializeField] private LayerMask collisionMask=~0;
        private float yaw,pitch=15f;
        private Vector3 smoothVelocity;
        public Transform Target { get=>target; set=>target=value; }

        private void Start()
        {
            if(target!=null) yaw=target.eulerAngles.y;
            Cursor.lockState=CursorLockMode.Locked;
        }
        private void LateUpdate()
        {
            if(target==null) return;
            if(Cursor.lockState==CursorLockMode.Locked)
            {
                yaw+=Input.GetAxis("Mouse X")*sensitivity*3f;
                pitch-=Input.GetAxis("Mouse Y")*sensitivity*3f;
                pitch=Mathf.Clamp(pitch,minPitch,maxPitch);
            }
            Vector3 pivot=target.position+pivotOffset;
            Quaternion rotation=Quaternion.Euler(pitch,yaw,0);
            Vector3 desired=pivot+rotation*new Vector3(0,0,-distance);
            Vector3 ray=pivot-desired;
            if(Physics.SphereCast(pivot,.22f,ray.normalized,out RaycastHit hit,ray.magnitude,collisionMask,QueryTriggerInteraction.Ignore))
                desired=pivot+ray.normalized*Mathf.Max(.35f,hit.distance-.12f);
            transform.position=Vector3.SmoothDamp(transform.position,desired,ref smoothVelocity,smoothTime);
            transform.rotation=rotation;
        }
        public void SetTarget(Transform value) { target=value; }
    }
}