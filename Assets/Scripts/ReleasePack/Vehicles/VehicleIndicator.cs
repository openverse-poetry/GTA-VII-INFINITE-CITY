using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class VehicleIndicator : MonoBehaviour { [SerializeField] Light left,right; public void SetLeft(bool v){if(left)left.enabled=v;} public void SetRight(bool v){if(right)right.enabled=v;} } }
