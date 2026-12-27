using System.Collections.Generic; using UnityEngine;
namespace InfiniteCity.World {
 public sealed class SpawnPointRegistry:MonoBehaviour {
  [SerializeField] private Transform[] points; public int Count=>points?.Length??0;
  public Transform GetRandom(){if(points==null||points.Length==0)return null;int start=Random.Range(0,points.Length);for(int i=0;i<points.Length;i++){var p=points[(start+i)%points.Length];if(p!=null)return p;}return null;}
  public Transform GetNearest(Vector3 position){Transform best=null;float d=float.PositiveInfinity;if(points==null)return null;foreach(var p in points){if(p==null)continue;float next=(p.position-position).sqrMagnitude;if(next<d){d=next;best=p;}}return best;}
 }
}