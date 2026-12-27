using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class VehicleSpawnRegistry : MonoBehaviour { static readonly System.Collections.Generic.List<Transform> spawned=new(); public void Register(){if(!spawned.Contains(transform))spawned.Add(transform);} public void Unregister(){spawned.Remove(transform);} public static int Count=>spawned.Count; } }
