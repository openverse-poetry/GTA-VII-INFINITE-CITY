using UnityEngine;
namespace InfiniteCity.Environment {
 [RequireComponent(typeof(Collider))] public sealed class WindZone:MonoBehaviour {
  [SerializeField] private Vector3 localDirection=Vector3.forward; [SerializeField,Min(0)] private float strength=5; [SerializeField] private bool gusting; [SerializeField,Min(0)] private float gustFrequency=1;
  private void Reset(){GetComponent<Collider>().isTrigger=true;}
  private void OnTriggerStay(Collider other){var body=other.attachedRigidbody;if(body==null)return;float factor=gusting?Mathf.PerlinNoise(Time.time*gustFrequency,0.17f):1f;body.AddForce(transform.TransformDirection(localDirection.normalized)*strength*factor,ForceMode.Acceleration);}
 }
}