using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class AIHealthRetreat : MonoBehaviour { [SerializeField] InfiniteCity.Combat.Damageable health; [SerializeField] float retreatBelow=.25f; public bool ShouldRetreat=>health&&health.NormalizedHealth<retreatBelow; } }
