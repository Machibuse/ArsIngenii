using UnityEngine;
using UnityEngine.InputSystem;

namespace ArsIngenii
{
    public class PlayerLook : MonoBehaviour
    {
        public Transform playerBody;
        public float mouseSensitivity = 20f;
        public InputAction lookAction;
        float xRotation = 0f;

        void Awake()
        {
            lookAction = new InputAction(type: InputActionType.Value, binding: "<Mouse>/delta");
        }
        
        void OnEnable()
        {
            lookAction.Enable();
            Cursor.lockState = CursorLockMode.Locked;
        }

        void OnDisable()
        {
            lookAction.Disable();
        }

        void Update()
        {
            Vector2 lookInput = Mouse.current.delta.ReadValue() * mouseSensitivity * Time.deltaTime;

            xRotation -= lookInput.y;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);

            Debug.Log("Mouse " + lookInput.x + " " + lookInput.y);

            transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            playerBody.Rotate(Vector3.up * lookInput.x);
        }
    }
}