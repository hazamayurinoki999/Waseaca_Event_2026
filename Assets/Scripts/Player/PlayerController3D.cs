using UnityEngine;

namespace EscapeGame.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController3D : MonoBehaviour
    {
        [Header("Movement")]
        public float walkSpeed = 3.5f;
        public float runSpeed = 6f;
        public float rotationSpeed = 10f;

        [Header("Jump / Gravity")]
        public float jumpHeight = 1.2f;
        public float gravity = -9.81f;
        public float groundCheckDistance = 0.2f;

        [Header("References")]
        public Transform cameraTransform;

        private CharacterController controller;
        private Vector3 velocity;
        private bool isGrounded;
        private float lastGroundedTime;

        void Start()
        {
            controller = GetComponent<CharacterController>();
            if (cameraTransform == null && UnityEngine.Camera.main != null)
                cameraTransform = UnityEngine.Camera.main.transform;
        }

        void Update()
        {
            // Improved ground check
            CheckGroundStatus();

            float inputX = Input.GetAxis("Horizontal");
            float inputZ = Input.GetAxis("Vertical");
            Vector3 input = new Vector3(inputX, 0f, inputZ);

            Vector3 move = Vector3.zero;
            if (input.sqrMagnitude > 0.001f)
            {
                Vector3 forward = Vector3.forward;
                Vector3 right = Vector3.right;
                if (cameraTransform != null)
                {
                    forward = Vector3.Scale(cameraTransform.forward, new Vector3(1, 0, 1)).normalized;
                    right = cameraTransform.right;
                }

                Vector3 moveDir = (forward * input.z + right * input.x).normalized;

                // Support both left and right shift for running
                bool isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                float speed = isRunning ? runSpeed : walkSpeed;
                move = moveDir * speed;

                // Rotate toward movement
                Quaternion target = Quaternion.LookRotation(moveDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
            }

            // Apply horizontal movement
            controller.Move(move * Time.deltaTime);

            // Ground handling
            if (isGrounded && velocity.y < 0f)
            {
                velocity.y = -2f;
            }

            // Jump with coyote time (0.1 second grace period)
            if (Input.GetButtonDown("Jump") && (isGrounded || Time.time - lastGroundedTime < 0.1f))
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            // Gravity
            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }

        /// <summary>
        /// RoomPortalから呼ばれる - テレポート時に速度をリセットして落下を防止
        /// </summary>
        public void ResetVelocity()
        {
            velocity = Vector3.zero;
        }

        private void CheckGroundStatus()
        {
            // Use both CharacterController.isGrounded and a raycast for more reliable ground detection
            RaycastHit hitInfo;
            bool raycastGrounded = Physics.Raycast(
                transform.position + Vector3.up * 0.1f,
                Vector3.down,
                out hitInfo,
                groundCheckDistance + 0.1f
            );

            isGrounded = controller.isGrounded || raycastGrounded;

            if (isGrounded)
            {
                lastGroundedTime = Time.time;
            }
        }
    }
}
