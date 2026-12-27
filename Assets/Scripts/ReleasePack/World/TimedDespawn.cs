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
    public sealed class TimedDespawn : MonoBehaviour { [SerializeField,Min(.1f)] float lifetime=10f; float age; void OnEnable(){age=0;} void Update(){age+=Time.deltaTime;if(age>=lifetime)gameObject.SetActive(false);} }
}
