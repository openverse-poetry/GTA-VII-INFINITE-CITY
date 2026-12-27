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
    public sealed class WeatherController : MonoBehaviour { public enum Weather { Clear,Cloudy,Rain,Storm,Fog } [SerializeField] Weather current; [SerializeField] ParticleSystem rain; public Weather Current=>current; public event System.Action<Weather> Changed; public void SetWeather(Weather value){if(current==value)return;current=value;if(rain){if(value==Weather.Rain||value==Weather.Storm){if(!rain.isPlaying)rain.Play();}else rain.Stop();}Changed?.Invoke(value);} }
}
