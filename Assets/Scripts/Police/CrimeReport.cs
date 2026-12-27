using System; using UnityEngine;
namespace InfiniteCity.Police {
 [Serializable] public sealed class CrimeReport { public string id; public string category; public Vector3 location; public int severity; public float timestamp; public bool resolved; }
 public sealed class CrimeReportBoard:MonoBehaviour {
  [SerializeField,Min(1)] private int capacity=100; private readonly System.Collections.Generic.List<CrimeReport> reports=new(); public event Action<CrimeReport> ReportAdded; public System.Collections.Generic.IReadOnlyList<CrimeReport> Reports=>reports;
  public void Add(string category,Vector3 position,int severity){var report=new CrimeReport{id=Guid.NewGuid().ToString("N"),category=category,location=position,severity=Mathf.Clamp(severity,1,5),timestamp=Time.time};reports.Add(report);if(reports.Count>capacity)reports.RemoveAt(0);ReportAdded?.Invoke(report);}
  public bool Resolve(string id){var r=reports.Find(x=>x.id==id);if(r==null||r.resolved)return false;r.resolved=true;return true;}
 }
}