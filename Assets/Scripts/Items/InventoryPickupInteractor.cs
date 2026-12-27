using UnityEngine;
namespace InfiniteCity.Items {
public sealed class InventoryPickupInteractor:MonoBehaviour {
 [SerializeField] PlayerInventory inventory;
 public bool TryCollect(WorldItemPickup pickup){if(!inventory||!pickup||!pickup.Item)return false;if(!inventory.TryAdd(pickup.Item,pickup.Quantity))return false;return pickup.TryCollect();}
}
}