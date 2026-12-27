using UnityEngine; using UnityEngine.Events;
namespace InfiniteCity.Items {
[RequireComponent(typeof(Collider))]
public sealed class WorldItemPickup:MonoBehaviour {
[SerializeField] WorldItemDefinition item;[SerializeField,Min(1)] int quantity=1;[SerializeField] UnityEvent onCollected;
public WorldItemDefinition Item=>item;public int Quantity=>quantity;
public bool TryCollect(){if(!item||!item.canBePickedUp||quantity<=0)return false;onCollected?.Invoke();gameObject.SetActive(false);return true;}
}}