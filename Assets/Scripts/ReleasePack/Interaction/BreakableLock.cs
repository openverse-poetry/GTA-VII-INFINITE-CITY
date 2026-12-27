using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class BreakableLock : MonoBehaviour { [SerializeField] int strength=3; [SerializeField] UnityEngine.Events.UnityEvent opened; int hits; public void Hit(){hits++;if(hits>=strength)opened?.Invoke();} } }
