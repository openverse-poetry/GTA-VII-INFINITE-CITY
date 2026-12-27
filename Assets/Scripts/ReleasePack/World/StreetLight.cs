using System.Collections;
using UnityEngine;
using System;
using GTA7.Economy;
using InfiniteCity.World;
using InfiniteCity.Police;
using InfiniteCity.Combat;
using InfiniteCity.Interaction;

namespace InfiniteCity.Generated
{
    public sealed class StreetLight : MonoBehaviour { [SerializeField] Light[] lights; [SerializeField] float onHour=19f,offHour=6f; public void ApplyHour(float hour){bool on=hour>=onHour||hour<offHour;foreach(var l in lights)if(l)l.enabled=on;} }
}
