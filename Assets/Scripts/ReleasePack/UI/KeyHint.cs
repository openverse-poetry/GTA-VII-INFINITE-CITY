using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class KeyHint : MonoBehaviour { [SerializeField] UnityEngine.UI.Text label; public void SetHint(string key,string action){if(label)label.text=key+" — "+action;} } }
