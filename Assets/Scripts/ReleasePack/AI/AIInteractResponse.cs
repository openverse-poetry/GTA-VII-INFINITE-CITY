using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class AIInteractResponse : MonoBehaviour { [SerializeField] UnityEngine.Events.UnityEvent response; public void Respond(){response?.Invoke();} } }
