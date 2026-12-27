using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class AIAlertState : MonoBehaviour { public enum Alert { Calm,Suspicious,Alerted,Combat } public Alert Current{get;private set;} public event System.Action<Alert> Changed; public void Set(Alert value){if(Current==value)return;Current=value;Changed?.Invoke(value);} } }
