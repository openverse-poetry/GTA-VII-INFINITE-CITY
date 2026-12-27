using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class ObjectiveEventRelay : MonoBehaviour { [SerializeField] ObjectiveCounter counter; [SerializeField] UnityEngine.Events.UnityEvent onComplete; void OnEnable(){if(counter)counter.Changed+=Changed;} void OnDisable(){if(counter)counter.Changed-=Changed;} void Changed(int current,int total){if(current>=total)onComplete?.Invoke();} } }
