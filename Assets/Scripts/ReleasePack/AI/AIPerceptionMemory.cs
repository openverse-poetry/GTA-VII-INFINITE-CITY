using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class AIPerceptionMemory : MonoBehaviour { [SerializeField] float memorySeconds=8; public Transform LastTarget{get;private set;} float seenAt; public void Remember(Transform t){LastTarget=t;seenAt=Time.time;} public bool HasMemory=>LastTarget&&Time.time-seenAt<=memorySeconds; } }
