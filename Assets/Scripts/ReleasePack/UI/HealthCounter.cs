using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class HealthCounter : MonoBehaviour { [SerializeField] UnityEngine.UI.Text label; public void SetHealth(float current,float max){if(label)label.text=Mathf.CeilToInt(current)+" / "+Mathf.CeilToInt(max);} } }
