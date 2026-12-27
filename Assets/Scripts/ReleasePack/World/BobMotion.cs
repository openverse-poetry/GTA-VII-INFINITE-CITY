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
    public sealed class BobMotion : MonoBehaviour { [SerializeField] float amplitude=.2f,frequency=1.5f; Vector3 origin; void Awake(){origin=transform.localPosition;} void Update(){transform.localPosition=origin+Vector3.up*Mathf.Sin(Time.time*frequency)*amplitude;} }
}
