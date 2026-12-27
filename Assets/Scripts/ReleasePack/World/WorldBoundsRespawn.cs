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
    public sealed class WorldBoundsRespawn : MonoBehaviour { [SerializeField] Vector3 center; [SerializeField] Vector3 size=new Vector3(1000,500,1000); [SerializeField] Transform fallback; void LateUpdate(){Vector3 p=transform.position;if(Mathf.Abs(p.x-center.x)>size.x*.5f||Mathf.Abs(p.y-center.y)>size.y*.5f||Mathf.Abs(p.z-center.z)>size.z*.5f){if(fallback)transform.SetPositionAndRotation(fallback.position,fallback.rotation);else transform.position=center;}} }
}
