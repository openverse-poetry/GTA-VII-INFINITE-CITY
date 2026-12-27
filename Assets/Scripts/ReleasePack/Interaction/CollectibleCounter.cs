using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class CollectibleCounter : MonoBehaviour { [SerializeField] string key="collectibles"; public int Count=>PlayerPrefs.GetInt(key,0); public void Add(){PlayerPrefs.SetInt(key,Count+1);PlayerPrefs.Save();} } }
