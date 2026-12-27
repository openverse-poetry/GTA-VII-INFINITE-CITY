using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class TriggerMessage : MonoBehaviour { [SerializeField] string message; public event System.Action<string> Shown; void OnTriggerEnter(Collider c){if(c.CompareTag("Player"))Shown?.Invoke(message);} } }
