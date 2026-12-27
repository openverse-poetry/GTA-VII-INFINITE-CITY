using System.Collections;
using UnityEngine;
using System;
using GTA7.Economy;
using InfiniteCity.World;
using InfiniteCity.Police;
using InfiniteCity.Combat;
using InfiniteCity.Interaction;

namespace InfiniteCity.Generated
{
    public sealed class AreaBoundary : MonoBehaviour { [SerializeField] Vector3 halfExtents = new Vector3(20,5,20); public bool Contains(Vector3 p) { Vector3 d = transform.InverseTransformPoint(p); return Mathf.Abs(d.x)<=halfExtents.x && Mathf.Abs(d.y)<=halfExtents.y && Mathf.Abs(d.z)<=halfExtents.z; } public Vector3 Clamp(Vector3 p) { Vector3 d=transform.InverseTransformPoint(p); d=new Vector3(Mathf.Clamp(d.x,-halfExtents.x,halfExtents.x),Mathf.Clamp(d.y,-halfExtents.y,halfExtents.y),Mathf.Clamp(d.z,-halfExtents.z,halfExtents.z)); return transform.TransformPoint(d); } }
}
