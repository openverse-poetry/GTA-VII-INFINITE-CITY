using System.Collections.Generic; using UnityEngine;
namespace InfiniteCity.Ecosystem {
public sealed class WildlifePopulationZone:MonoBehaviour {
[SerializeField] WildlifeSpecies species; [SerializeField,Min(0)] int maxActive=12;
[SerializeField] float spawnRadius=80,respawnSeconds=45; [SerializeField] LayerMask groundMask=~0;
readonly List<GameObject> active=new List<GameObject>(); float nextSpawn;
void Update(){active.RemoveAll(x=>x==null);if(!species||!species.worldPrefab||active.Count>=maxActive||Time.time<nextSpawn)return;
nextSpawn=Time.time+respawnSeconds;Vector2 p=Random.insideUnitCircle*spawnRadius;
Vector3 origin=transform.position+new Vector3(p.x,100,p.y);
if(!Physics.Raycast(origin,Vector3.down,out var hit,200,groundMask))return;
active.Add(Instantiate(species.worldPrefab,hit.point,Quaternion.Euler(0,Random.Range(0,360),0),transform));}
public void SetPopulationEnabled(bool value){foreach(var item in active)if(item)item.SetActive(value);}
}}