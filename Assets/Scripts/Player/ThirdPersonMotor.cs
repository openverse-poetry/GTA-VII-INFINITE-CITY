using UnityEngine;

namespace InfiniteCity.Player {
    [RequireComponent(typeof(CharacterController))]
    public sealed class ThirdPersonMotor : MonoBehaviour {
        [SerializeField] Transform cameraTransform;
        [SerializeField] float walkSpeed = 4.5f, sprintSpeed = 7.2f, rotationSharpness = 14f;
        [SerializeField] float gravity = -24f, jumpHeight = 1.15f;
        CharacterController controller; Vector3 verticalVelocity;
        void Awake() { controller = GetComponent<CharacterController>(); }
        void Update() {
            if (Time.timeScale == 0f) return;
            Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            input = Vector2.ClampMagnitude(input, 1f);
            Vector3 forward = cameraTransform ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized : transform.forward;
            Vector3 right = cameraTransform ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized : transform.right;
            Vector3 direction = right * input.x + forward * input.y;
            if (direction.sqrMagnitude > .001f) {
                Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSharpness * Time.deltaTime);
            }
            float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
            controller.Move(direction * speed * Time.deltaTime);
            if (controller.isGrounded && verticalVelocity.y < 0) verticalVelocity.y = -2f;
            if (controller.isGrounded && Input.GetButtonDown("Jump")) verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move(verticalVelocity * Time.deltaTime);
        }
        public void SetCamera(Transform value) { cameraTransform = value; }
    }
}