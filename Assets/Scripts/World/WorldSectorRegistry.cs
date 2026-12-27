using System.Collections.Generic; using UnityEngine;
namespace InfiniteCity.World {
 [DisallowMultipleComponent] public sealed class WorldSectorRegistry:MonoBehaviour {
  [SerializeField] private WorldSector[] sectors; private readonly Dictionary<string,WorldSector> byId=new();
  private void Awake(){byId.Clear();if(sectors==null)return;foreach(var sector in sectors)if(sector!=null&&!string.IsNullOrWhiteSpace(sector.Id)&&!byId.ContainsKey(sector.Id))byId.Add(sector.Id,sector);}
  public bool TryGet(string id,out WorldSector sector)=>byId.TryGetValue(id,out sector);
  public int SetAllLoaded(bool loaded){int changed=0;foreach(var sector in sectors){if(sector==null)continue;var root=sector.gameObject;if(root.activeSelf!=loaded){root.SetActive(loaded);changed++;}}return changed;}
  public string[] GetSectorIds(){var ids=new List<string>(byId.Keys);ids.Sort(System.StringComparer.Ordinal);return ids.ToArray();}
 }
}