using System; using System.Collections.Generic; using UnityEngine;
namespace InfiniteCity.Ecosystem {
[Serializable] public sealed class SpeciesPopulationEntry { public string speciesId,zoneId; public int estimatedCount; public float healthIndex=1; }
[Serializable] public sealed class WildlifePopulationSave { public int schemaVersion=1; public List<SpeciesPopulationEntry> entries=new List<SpeciesPopulationEntry>(); }
public sealed class WildlifePopulationLedger:MonoBehaviour {
 [SerializeField] List<SpeciesPopulationEntry> entries=new List<SpeciesPopulationEntry>();
 public int GetCount(string speciesId,string zoneId){var e=Find(speciesId,zoneId);return e==null?0:e.estimatedCount;}
 public void RegisterBirth(string speciesId,string zoneId,int count=1){if(count<=0)return;var e=GetOrCreate(speciesId,zoneId);e.estimatedCount+=count;e.healthIndex=Mathf.Clamp01(e.healthIndex+.01f);}
 public void RegisterLoss(string speciesId,string zoneId,int count=1){if(count<=0)return;var e=GetOrCreate(speciesId,zoneId);e.estimatedCount=Mathf.Max(0,e.estimatedCount-count);e.healthIndex=Mathf.Clamp01(e.healthIndex-.02f*count);}
 public void SimulateRecovery(float elapsedDays){foreach(var e in entries)if(e!=null)e.healthIndex=Mathf.Clamp01(e.healthIndex+Mathf.Max(0,elapsedDays)*.002f);}
 SpeciesPopulationEntry Find(string id,string zone){return entries.Find(e=>e!=null&&e.speciesId==id&&e.zoneId==zone);}
 SpeciesPopulationEntry GetOrCreate(string id,string zone){var e=Find(id,zone);if(e!=null)return e;e=new SpeciesPopulationEntry{speciesId=id,zoneId=zone};entries.Add(e);return e;}
 public WildlifePopulationSave Capture()=>new WildlifePopulationSave{entries=new List<SpeciesPopulationEntry>(entries)};
 public void Restore(WildlifePopulationSave save){entries.Clear();if(save?.entries!=null)foreach(var e in save.entries)if(e!=null)entries.Add(new SpeciesPopulationEntry{speciesId=e.speciesId,zoneId=e.zoneId,estimatedCount=Mathf.Max(0,e.estimatedCount),healthIndex=Mathf.Clamp01(e.healthIndex)});}
}
}