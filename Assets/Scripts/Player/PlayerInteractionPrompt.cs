using UnityEngine; using UnityEngine.UI;
namespace InfiniteCity.UI {
 public sealed class PlayerInteractionPrompt:MonoBehaviour {
  [SerializeField] private InteractionScanner scanner; [SerializeField] private Text label;
  private void OnEnable(){if(scanner!=null)scanner.TargetChanged+=OnTarget;}
  private void OnDisable(){if(scanner!=null)scanner.TargetChanged-=OnTarget;}
  private void OnTarget(IInteractable target){if(label==null)return;label.text=target==null?string.Empty:"[E] "+target.Prompt;label.enabled=target!=null;}
 }
}