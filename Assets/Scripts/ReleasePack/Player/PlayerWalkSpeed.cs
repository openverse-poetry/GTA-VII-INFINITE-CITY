using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class PlayerWalkSpeed : MonoBehaviour { [SerializeField] CharacterController controller; [SerializeField] float speed=4; public void Move(Vector3 direction){if(controller)controller.Move(direction*speed*Time.deltaTime);} } }
