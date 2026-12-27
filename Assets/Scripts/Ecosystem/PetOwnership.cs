using UnityEngine;
namespace InfiniteCity.Ecosystem {
public sealed class PetOwnership:MonoBehaviour {
[SerializeField] WildlifeSpecies species; [SerializeField] string ownerId; [SerializeField] Transform followTarget;
[SerializeField] float followDistance=2.5f,followSpeed=2.8f;
public bool IsOwned=>!string.IsNullOrEmpty(ownerId);
public bool AssignOwner(string id){if(!species||!species.canBeKeptAsPet||string.IsNullOrWhiteSpace(id))return false;ownerId=id;return true;}
public void SetFollowTarget(Transform target)=>followTarget=target;
void Update(){if(!IsOwned||!followTarget)return;Vector3 d=followTarget.position-transform.position;if(d.magnitude>followDistance)transform.position+=d.normalized*followSpeed*Time.deltaTime;}
}}