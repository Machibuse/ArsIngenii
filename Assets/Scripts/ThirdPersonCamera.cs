using UnityEngine;

namespace ArsIngenii
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        public Transform target;        // Spielerobjekt
        public Vector3 offset = new Vector3(0f, 2f, -5f); // Position relativ zum Spieler
        public float smoothSpeed = 0.125f;

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPosition = target.position + target.TransformDirection(offset);
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, 0.01f);
            transform.position = smoothedPosition;

            transform.LookAt(target);
        }
    }
}