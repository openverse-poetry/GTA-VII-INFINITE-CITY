using UnityEngine;
using UnityEngine.Events;
namespace InfiniteCity.Vehicles {
 [DisallowMultipleComponent] public sealed class VehicleSeat:MonoBehaviour {
  [SerializeField] private Transform seatAnchor; [SerializeField] private Transform exitPoint; [SerializeField] private Behaviour[] disableWhileOccupied; [SerializeField] private Rigidbody vehicleBody; [SerializeField] private UnityEvent onEnter,onExit;
  public GameObject Occupant {get;private set;} public bool IsOccupied=>Occupant!=null;
  public bool TryEnter(GameObject actor){if(actor==null||IsOccupied||!actor.CompareTag("Player"))return false;var controller=actor.GetComponent<CharacterController>();if(controller!=null)controller.enabled=false;var motor=actor.GetComponent<InfiniteCity.Player.ThirdPersonMotor>();if(motor!=null)motor.enabled=false;Occupant=actor;actor.transform.SetParent(seatAnchor!=null?seatAnchor:transform,false);actor.transform.localPosition=Vector3.zero;actor.transform.localRotation=Quaternion.identity;foreach(var b in disableWhileOccupied)if(b!=null)b.enabled=false;onEnter?.Invoke();return true;}
  public bool TryExit(){if(!IsOccupied)return false;var actor=Occupant;Occupant=null;actor.transform.SetParent(null,true);if(exitPoint!=null)actor.transform.SetPositionAndRotation(exitPoint.position,exitPoint.rotation);var controller=actor.GetComponent<CharacterController>();if(controller!=null)controller.enabled=true;var motor=actor.GetComponent<InfiniteCity.Player.ThirdPersonMotor>();if(motor!=null)motor.enabled=true;foreach(var b in disableWhileOccupied)if(b!=null)b.enabled=true;onExit?.Invoke();return true;}
  private void OnDisable(){if(IsOccupied)TryExit();}
 }
}