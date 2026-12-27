using System; using UnityEngine;
namespace InfiniteCity.World {
 [RequireComponent(typeof(Collider))] public sealed class AreaTriggerEvent:MonoBehaviour {
  [SerializeField] private string requiredTag="Player"; public event Action<GameObject> Entered,Exited;
  private void Reset(){GetComponent<Collider>().isTrigger=true;}
  private void OnTriggerEnter(Collider other){if(other.CompareTag(requiredTag))Entered?.Invoke(other.gameObject);}
  private void OnTriggerExit(Collider other){if(other.CompareTag(requiredTag))Exited?.Invoke(other.gameObject);}
 }
}