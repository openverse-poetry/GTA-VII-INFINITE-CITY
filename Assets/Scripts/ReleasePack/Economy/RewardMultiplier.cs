using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class RewardMultiplier : MonoBehaviour { [SerializeField,Range(1,5)] float multiplier=1.5f; public long Apply(long baseReward)=>(long)Mathf.Max(0,baseReward*multiplier); } }
