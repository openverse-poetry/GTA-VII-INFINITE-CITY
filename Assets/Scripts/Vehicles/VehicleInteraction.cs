using UnityEngine;
using InfiniteCity.World;
namespace InfiniteCity.Vehicles {
 [DisallowMultipleComponent] public sealed class VehicleInteraction:MonoBehaviour,IInteractable {
  [SerializeField] private VehicleSeat driverSeat; [SerializeField] private string prompt="Enter vehicle"; public string Prompt=>driverSeat!=null&&driverSeat.IsOccupied?"Vehicle occupied":prompt;
  public void Interact(GameObject actor){if(driverSeat==null||actor==null)return;if(driverSeat.IsOccupied&&driverSeat.Occupant==actor)driverSeat.TryExit();else driverSeat.TryEnter(actor);}
 }
}