using UnityEngine;
namespace InfiniteCity.World {
 [DisallowMultipleComponent] public sealed class WorldSector:MonoBehaviour {
  [SerializeField] private string sectorId; [SerializeField] private Transform contentRoot; [SerializeField,Min(0)] private float activationDistance=350; [SerializeField,Min(0)] private float unloadDistance=450; [SerializeField] private bool keepLoadedAtStart;
  private Transform viewer; private bool initialized;
  public string Id=>sectorId; public bool IsLoaded=>contentRoot!=null&&contentRoot.gameObject.activeSelf;
  private void Start(){if(contentRoot==null)contentRoot=transform;var cam=Camera.main;viewer=cam!=null?cam.transform:null;if(!keepLoadedAtStart)contentRoot.gameObject.SetActive(false);initialized=true;}
  private void Update(){if(!initialized||viewer==null||contentRoot==null)return;float d=(viewer.position-transform.position).sqrMagnitude;if(!IsLoaded&&d<=activationDistance*activationDistance)contentRoot.gameObject.SetActive(true);else if(IsLoaded&&d>=unloadDistance*unloadDistance)contentRoot.gameObject.SetActive(false);}
  public void SetViewer(Transform value){viewer=value;}
  private void OnDrawGizmosSelected(){Gizmos.color=Color.cyan;Gizmos.DrawWireSphere(transform.position,activationDistance);Gizmos.color=Color.gray;Gizmos.DrawWireSphere(transform.position,unloadDistance);}
 }
}