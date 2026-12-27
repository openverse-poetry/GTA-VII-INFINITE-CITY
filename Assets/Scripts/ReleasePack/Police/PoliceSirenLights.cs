using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class PoliceSirenLights : MonoBehaviour { [SerializeField] Light[] lights; [SerializeField] float flashRate=5; void Update(){bool on=Mathf.Sin(Time.time*flashRate)>0;foreach(var l in lights)if(l)l.enabled=on;} } }
