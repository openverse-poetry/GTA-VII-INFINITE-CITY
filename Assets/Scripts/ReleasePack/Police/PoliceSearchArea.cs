using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class PoliceSearchArea : MonoBehaviour { [SerializeField] Vector3 size=new Vector3(30,10,30); public bool Contains(Vector3 p){Vector3 d=transform.InverseTransformPoint(p);return Mathf.Abs(d.x)<=size.x/2&&Mathf.Abs(d.y)<=size.y/2&&Mathf.Abs(d.z)<=size.z/2;} } }
