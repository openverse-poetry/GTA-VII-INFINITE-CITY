using UnityEngine;
namespace InfiniteCity.Items {
public enum ItemCategory { Food,Drink,Tool,Electronics,Clothing,Furniture,Medical,Document,Collectible,Material,VehiclePart,Contraband,Misc }
[CreateAssetMenu(menuName="Infinite City/Items/World Item")]
public sealed class WorldItemDefinition:ScriptableObject {
public string itemId,displayName;[TextArea] public string description;public ItemCategory category;
[Min(0)] public float massKg,baseValue;[Min(0)] public int stackLimit=1;
public bool canBePickedUp=true,canBeUsed,canBeDamaged;public GameObject worldPrefab;
}}