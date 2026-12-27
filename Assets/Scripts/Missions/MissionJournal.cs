using System; using System.Collections.Generic; using UnityEngine;
namespace InfiniteCity.Missions {
 public sealed class MissionJournal:MonoBehaviour {
  private readonly HashSet<string> completed=new(); private readonly Dictionary<string,int> progress=new(); public event Action<string> MissionCompleted;
  public bool IsCompleted(string id)=>completed.Contains(id);
  public int GetProgress(string id)=>progress.TryGetValue(id,out int v)?v:0;
  public void AddProgress(string id,int amount,int target){if(string.IsNullOrWhiteSpace(id)||amount<=0||target<=0||completed.Contains(id))return;int next=Mathf.Min(target,GetProgress(id)+amount);progress[id]=next;if(next>=target){completed.Add(id);MissionCompleted?.Invoke(id);}}
  public string[] GetCompletedIds(){var result=new string[completed.Count];completed.CopyTo(result);Array.Sort(result,StringComparer.Ordinal);return result;}
 }
}