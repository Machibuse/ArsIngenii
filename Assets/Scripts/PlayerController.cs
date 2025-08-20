using UnityEngine;
using UnityEngine.InputSystem;

namespace ArsIngenii
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerController : MonoBehaviour
    {
        public float moveSpeed = 5f;

        private Rigidbody body;
        private Vector2 moveInput;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        private void OnEnable()
        {
            // Input-Aktionen manuell erstellen
            var playerAction = new InputAction(type: InputActionType.Value, binding: "<Keyboard>/w");
            playerAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");

            playerAction.performed += ctx =>
            {
                Debug.Log(ctx.ReadValue<Vector2>().x+" "+ctx.ReadValue<Vector2>().y);
                moveInput = ctx.ReadValue<Vector2>();
            };
            playerAction.canceled += ctx =>
            {
                moveInput = Vector2.zero;
            };

            playerAction.Enable();
        }

        private void FixedUpdate()
        {
                // Compute camera-relative movement on the horizontal plane (XZ)
            Transform cam = Camera.main != null ? Camera.main.transform : null;

            Vector3 camForward, camRight;
            if (cam != null)
            {
                camForward = cam.forward; camForward.y = 0f; camForward.Normalize();
                camRight = cam.right; camRight.y = 0f; camRight.Normalize();
            }
            else
            {
                // Fallback to world axes if no main camera is found
                camForward = Vector3.forward;
                camRight = Vector3.right;
            }

            Vector3 moveDir = (camRight * moveInput.x + camForward * moveInput.y);
            if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();
            Vector3 move = moveDir * moveSpeed;

            // Preserve current Y velocity (gravity/jumps), only override horizontal components
            Vector3 velocity = body.linearVelocity;
            velocity.x = move.x;
            velocity.z = move.z;
            body.linearVelocity = velocity;
        }
    }
}