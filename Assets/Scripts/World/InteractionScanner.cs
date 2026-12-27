using System; using UnityEngine;
namespace InfiniteCity.World {
 public interface IInteractable { string Prompt {get;} void Interact(GameObject actor); }
 public sealed class InteractionScanner:MonoBehaviour {
  [SerializeField] private Camera viewCamera; [SerializeField,Min(0.1f)] private float distance=3f; [SerializeField] private LayerMask layers=~0; public event Action<IInteractable> TargetChanged; private IInteractable current;
  private void Update(){IInteractable next=null;if(viewCamera!=null&&Physics.Raycast(viewCamera.transform.position,viewCamera.transform.forward,out RaycastHit hit,distance,layers)){next=hit.collider.GetComponentInParent<MonoBehaviour>() as IInteractable;} if(!ReferenceEquals(current,next)){current=next;TargetChanged?.Invoke(current);} if(current!=null&&Input.GetKeyDown(KeyCode.E)){current.Interact(gameObject);}}
 }
}