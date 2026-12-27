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
    public sealed class Rotator : MonoBehaviour { [SerializeField] Vector3 degreesPerSecond=new Vector3(0,60,0); void Update(){transform.Rotate(degreesPerSecond*Time.deltaTime,Space.Self);} }
}
