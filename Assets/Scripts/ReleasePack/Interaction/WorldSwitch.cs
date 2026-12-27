using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class WorldSwitch : MonoBehaviour { [SerializeField] GameObject[] targets; public void SetAll(bool value){foreach(var t in targets)if(t)t.SetActive(value);} } }
