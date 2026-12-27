using UnityEngine;
using InfiniteCity.Economy;
namespace InfiniteCity.World {
 public sealed class CityPickup:MonoBehaviour,IInteractable {
  [SerializeField] private int cashAmount=25; [SerializeField] private string pickupId="pickup-default"; public string Prompt=>"Collect $"+cashAmount;
  public void Interact(GameObject actor){WalletService wallet=FindObjectOfType<WalletService>();if(wallet==null||!wallet.TryCredit(cashAmount,pickupId))return;Destroy(gameObject);}
 }
}