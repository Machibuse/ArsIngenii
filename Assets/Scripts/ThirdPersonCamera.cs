using UnityEngine;
using UnityEngine.InputSystem;

namespace ArsIngenii
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        public Transform target;        // Spielerobjekt
        public Vector3 offset = new Vector3(0f, 2f, -5f); // Start-Offset (wird in Distanz für Orbit umgerechnet)
        public float mouseSensitivity = 0.2f;
        public float minPitch = -90f;
        public float maxPitch = 90f;

        private float yaw;   // Rotation um die Y-Achse (Links/Rechts)
        private float pitch; // Rotation um die X-Achse (Hoch/Runter)
        private float radius; // Abstand zum Ziel

        private void OnEnable()
        {
            // Cursor zentrieren in der mitte vom Bildschirm (GameView)
            Cursor.lockState = CursorLockMode.Locked;
        }

        private void Start()
        {
            if (target == null)
                return;

            // Radius aus anfänglichem Offset bestimmen
            radius = offset.magnitude;
            if (radius < 0.001f)
                radius = 5f; // Fallback

            // Anfangswinkel aus aktueller Kameraposition ableiten
            Vector3 dir = (transform.position - target.position).normalized;
            // Yaw aus X/Z-Ebene
            yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            // Pitch aus vertikalem Anteil, Clamp sinnvoll wegen gleitkomma ungenauigkeit, aber eigentlich kann y nicht < -1 oder > 1 sein
            pitch = Mathf.Asin(Mathf.Clamp(dir.y, -1f, 1f)) * Mathf.Rad2Deg;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        private void LateUpdate()
        {
            if (target == null) return;

            // Mausbewegungen lesen und auf Winkel anwenden
            Vector2 lookInput = Mouse.current != null ? Mouse.current.delta.ReadValue() * mouseSensitivity : Vector2.zero;
            yaw += lookInput.x;
            pitch -= lookInput.y;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            // Aus Winkeln Zielposition berechnen (Orbit um das Ziel)
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desiredPosition = target.position + rot * new Vector3(0f, 0f, -radius);

            // Weiches Folgen
            //Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = desiredPosition;

            // Immer auf das Ziel blicken
            transform.LookAt(target);
        }
    }
}