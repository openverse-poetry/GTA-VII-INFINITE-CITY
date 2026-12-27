using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class PlayerLookAtPoint : MonoBehaviour { [SerializeField] float turnSpeed=8; public void LookAt(Vector3 point){Vector3 d=point-transform.position;d.y=0;if(d.sqrMagnitude>.001f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(d),turnSpeed*Time.deltaTime);} } }
