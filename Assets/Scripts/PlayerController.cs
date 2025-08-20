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
        private InputAction moveAction;
        [SerializeField] private Transform cameraTransform; // optional reference to driving camera

        // Cache delegates to avoid per-subscribe/unsubscribe allocations
        private System.Action<InputAction.CallbackContext> movePerformedHandler;
        private System.Action<InputAction.CallbackContext> moveCanceledHandler;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            // Create delegate instance once
            movePerformedHandler = OnMoveActionPerformed;
            moveCanceledHandler = OnMoveActionCanceled;
        }

        private void OnEnable()
        {
            // Input-Aktion als Feld erstellen und nur den 2DVector-Composite für WASD nutzen
            moveAction = new InputAction(type: InputActionType.Value);
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Left", "<Keyboard>/a")
                .With("Down", "<Keyboard>/s")
                .With("Right", "<Keyboard>/d");

            moveAction.performed += movePerformedHandler;
            moveAction.canceled += moveCanceledHandler;

            moveAction.Enable();

            // Resolve a camera transform if none is assigned in the Inspector
            if (cameraTransform == null)
            {
                var tpc = FindObjectOfType<ArsIngenii.ThirdPersonCamera>();
                if (tpc != null) cameraTransform = tpc.transform;
                else if (Camera.main != null) cameraTransform = Camera.main.transform;
                else
                {
                    // As a last resort, try any enabled Camera in the scene
                    var anyCam = Object.FindObjectOfType<Camera>();
                    if (anyCam != null) cameraTransform = anyCam.transform;
                }
            }
        }

        private void OnMoveActionCanceled(InputAction.CallbackContext ctx)
        {
            moveInput = Vector2.zero;
        }

        private void OnMoveActionPerformed(InputAction.CallbackContext ctx)
        {
            moveInput = ctx.ReadValue<Vector2>();
        }

        private void OnDisable()
        {
            if (moveAction != null)
            {
                moveAction.performed -= movePerformedHandler;
                moveAction.canceled -= moveCanceledHandler;
                moveAction.Disable();
                moveAction.Dispose();
                moveAction = null;
            }
        }

        /// <summary>
        /// 1 Sekunde für eine 180 Grad drehung wenn die Richtung gewechselt wird
        /// </summary>
        public float rotateSpeedDegPerSec = 180f;

        private void FixedUpdate()
        {
            // Compute camera-relative movement on the horizontal plane (XZ)
            Transform cam = cameraTransform;

            Vector3 camForward, camRight;
            if (cam != null)
            {
                camForward = cam.forward; camForward.y = 0f; camForward.Normalize();
                camRight = cam.right; camRight.y = 0f; camRight.Normalize();
            }
            else
            {
                // Fallback to world axes if no camera reference is found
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

            // Determine desired facing: RMB -> face camera forward; else -> face movement dir
            Vector3 desiredFacing = Vector3.zero;
            bool rmbHeld = Mouse.current != null && Mouse.current.rightButton.isPressed;
            if (rmbHeld && cam != null)
            {
                desiredFacing = camForward; // already flattened and normalized
            }
            else if (moveDir.sqrMagnitude > 0.0001f)
            {
                desiredFacing = moveDir;
            }

            // Smoothly rotate the character to face desired direction (yaw only)
            if (desiredFacing.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(desiredFacing, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRot,
                    rotateSpeedDegPerSec * Time.fixedDeltaTime
                );
            }
        }
    }
}