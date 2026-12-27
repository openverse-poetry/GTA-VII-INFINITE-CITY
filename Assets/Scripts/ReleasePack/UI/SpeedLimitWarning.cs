using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class SpeedLimitWarning : MonoBehaviour { [SerializeField] UnityEngine.UI.Text label; [SerializeField] float limit=50; public void SetSpeed(float speed){if(label)label.enabled=speed>limit;} } }
