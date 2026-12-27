using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class PlayerGroundProbe : MonoBehaviour { [SerializeField] Transform probe; [SerializeField] float radius=.2f; [SerializeField] LayerMask ground; public bool IsGrounded=>Physics.CheckSphere(probe?probe.position:transform.position,radius,ground); } }
