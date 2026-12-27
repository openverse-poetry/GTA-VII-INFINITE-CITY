using UnityEngine; using UnityEngine.Events;
namespace InfiniteCity.Ecosystem {
public sealed class WildlifeHarvest:MonoBehaviour {
[SerializeField] WildlifeSpecies species; [SerializeField] bool harvestable=true; [SerializeField] UnityEvent onHarvested; bool harvested;
public WildlifeSpecies Species=>species;
public bool TryHarvest(){if(!harvestable||harvested||!species)return false;harvested=true;onHarvested?.Invoke();gameObject.SetActive(false);return true;}
}}