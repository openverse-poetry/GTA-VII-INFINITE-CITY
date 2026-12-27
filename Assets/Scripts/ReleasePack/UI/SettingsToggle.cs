using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class SettingsToggle : MonoBehaviour { [SerializeField] string key="settings.toggle"; public bool Value{get=>PlayerPrefs.GetInt(key,0)==1;set{PlayerPrefs.SetInt(key,value?1:0);PlayerPrefs.Save();}} } }
