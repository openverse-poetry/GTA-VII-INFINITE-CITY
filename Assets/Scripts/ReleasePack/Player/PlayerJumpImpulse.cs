using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class PlayerJumpImpulse : MonoBehaviour { [SerializeField] Rigidbody body; [SerializeField] float impulse=5; public void Jump(){if(body&&Physics.Raycast(transform.position,Vector3.down,1.2f))body.AddForce(Vector3.up*impulse,ForceMode.Impulse);} } }
