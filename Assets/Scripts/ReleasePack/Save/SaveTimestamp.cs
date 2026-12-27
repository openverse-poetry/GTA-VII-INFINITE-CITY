using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class SaveTimestamp : MonoBehaviour { [SerializeField] string key="save.timestamp"; public void Stamp(){PlayerPrefs.SetString(key,DateTime.UtcNow.ToString("o"));} public string Read()=>PlayerPrefs.GetString(key,""); } }
