using System; using UnityEngine;
namespace InfiniteCity.Economy {
 [DisallowMultipleComponent] public sealed class PropertyOwnership:MonoBehaviour {
  [SerializeField] private string propertyId; [SerializeField] private string displayName; [SerializeField,Min(0)] private int askingPrice=25000; [SerializeField] private WalletService wallet; [SerializeField] private string ownerId;
  public string PropertyId=>propertyId; public string DisplayName=>displayName; public bool IsOwned=>!string.IsNullOrEmpty(ownerId); public string OwnerId=>ownerId; public event Action<string> OwnershipChanged;
  public bool TryPurchase(string buyerId){if(string.IsNullOrWhiteSpace(buyerId)||IsOwned||wallet==null||string.IsNullOrWhiteSpace(propertyId))return false;if(!wallet.TryDebit(askingPrice,"property:"+propertyId+":"+buyerId))return false;ownerId=buyerId;OwnershipChanged?.Invoke(ownerId);return true;}
  public bool Transfer(string newOwnerId){if(!IsOwned||string.IsNullOrWhiteSpace(newOwnerId)||newOwnerId==ownerId)return false;ownerId=newOwnerId;OwnershipChanged?.Invoke(ownerId);return true;}
 }
}