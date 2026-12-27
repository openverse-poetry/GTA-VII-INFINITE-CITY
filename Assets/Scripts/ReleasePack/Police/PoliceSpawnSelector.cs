using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class PoliceSpawnSelector : MonoBehaviour { [SerializeField] PoliceSpawnPoint[] points; public PoliceSpawnPoint GetNearest(Vector3 p){PoliceSpawnPoint best=null;float score=float.MaxValue;foreach(var x in points)if(x){float s=Vector3.Distance(p,x.Position)/Mathf.Max(1,x.Priority);if(s<score){score=s;best=x;}}return best;} } }
