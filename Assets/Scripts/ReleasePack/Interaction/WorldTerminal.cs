using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class WorldTerminal : MonoBehaviour { [SerializeField] UnityEngine.Events.UnityEvent onActivated; public void Activate(){onActivated?.Invoke();} } }
