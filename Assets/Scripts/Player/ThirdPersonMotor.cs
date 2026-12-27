using UnityEngine;
namespace InfiniteCity.Player {
 [RequireComponent(typeof(CharacterController))] public sealed class ThirdPersonMotor:MonoBehaviour {
  [SerializeField] private Transform cameraTransform; [SerializeField,Min(0)] private float walkSpeed=4f,sprintSpeed=7f,turnSharpness=12f,jumpHeight=1.2f,gravity=-20f;
  private CharacterController controller; private float verticalSpeed;
  private void Awake(){controller=GetComponent<CharacterController>(); if(cameraTransform==null&&Camera.main!=null)cameraTransform=Camera.main.transform;}
  private void Update(){if(cameraTransform==null)return; float x=Input.GetAxisRaw("Horizontal"),z=Input.GetAxisRaw("Vertical"); Vector3 forward=Vector3.ProjectOnPlane(cameraTransform.forward,Vector3.up).normalized; Vector3 right=Vector3.ProjectOnPlane(cameraTransform.right,Vector3.up).normalized; Vector3 move=Vector3.ClampMagnitude(forward*z+right*x,1f); if(controller.isGrounded){verticalSpeed=-2f;if(Input.GetButtonDown("Jump"))verticalSpeed=Mathf.Sqrt(jumpHeight*-2f*gravity);} verticalSpeed+=gravity*Time.deltaTime; controller.Move((move*(Input.GetKey(KeyCode.LeftShift)?sprintSpeed:walkSpeed)+Vector3.up*verticalSpeed)*Time.deltaTime); if(move.sqrMagnitude>0.001f){Quaternion target=Quaternion.LookRotation(move);transform.rotation=Quaternion.Slerp(transform.rotation,target,turnSharpness*Time.deltaTime);}}
 }
}