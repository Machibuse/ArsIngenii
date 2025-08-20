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
            
            Vector3 inputVector = new Vector3(moveInput.x, 0f, moveInput.y);
            Vector3 move = transform.TransformDirection(inputVector) * moveSpeed;
            //Vector3 move = new Vector3(moveInput.x, 0f, moveInput.y) * moveSpeed;
            
            Vector3 velocity = body.linearVelocity;
            velocity.x = move.x;
            velocity.z = move.z;
            body.linearVelocity = velocity;            
            
        }
    }
}