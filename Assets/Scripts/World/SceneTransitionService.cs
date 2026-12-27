using System.Collections; using UnityEngine; using UnityEngine.SceneManagement;
namespace InfiniteCity.World {
 public sealed class SceneTransitionService:MonoBehaviour {
  [SerializeField,Min(0)] private float delay; private bool loading;
  public void Load(string sceneName){if(loading||string.IsNullOrWhiteSpace(sceneName))return;StartCoroutine(LoadRoutine(sceneName));}
  private IEnumerator LoadRoutine(string sceneName){loading=true;if(delay>0)yield return new WaitForSeconds(delay);var operation=SceneManager.LoadSceneAsync(sceneName);if(operation==null){loading=false;yield break;}while(!operation.isDone)yield return null;loading=false;}
 }
}