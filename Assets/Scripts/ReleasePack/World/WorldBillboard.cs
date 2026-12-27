using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class WorldBillboard : MonoBehaviour { [SerializeField] Camera view; void LateUpdate(){if(!view)view=Camera.main;if(view)transform.forward=view.transform.forward;} } }
