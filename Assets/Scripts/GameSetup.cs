using UnityEngine;

namespace ArsIngenii
{
    public class GameSetup : MonoBehaviour
    {
        void Start()
        {
            CreateTerrain();
            CreatePlayer();
        }

        private static void CreatePlayer()
        {
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            player.transform.position = new Vector3(100f / 2, 100, 100f / 2);
            player.transform.localScale = new Vector3(0.6f, 1.75f, 0.3f);
            player.name = "Player";
            

            // Optional: Körper einfärben
            var bodyRenderer = player.GetComponent<Renderer>();
            if (bodyRenderer != null)
            {
                bodyRenderer.material.color = new Color(0.85f, 0.95f, 1f);
            }

            // Physik & Steuerung
            Rigidbody rb = player.AddComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeRotation; // damit die Figur nicht kippt
            player.AddComponent<PlayerController>();

            // Augen erzeugen
            GameObject leftEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leftEye.name = "Eye_L";
            GameObject rightEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rightEye.name = "Eye_R";

            // Collider der Augen entfernen (sonst stören sie die Physik/Kollisionen)
            var leCol = leftEye.GetComponent<Collider>();
            if (leCol) Object.Destroy(leCol);
            var reCol = rightEye.GetComponent<Collider>();
            if (reCol) Object.Destroy(reCol);

            // Eltern setzen (direkt unter Player, damit sie rund bleiben trotz Body-Skalierung)
            leftEye.transform.SetParent(player.transform, worldPositionStays: true);
            rightEye.transform.SetParent(player.transform, worldPositionStays: true);

            // Augen optisch (weiß)
            var leRend = leftEye.GetComponent<Renderer>();
            var reRend = rightEye.GetComponent<Renderer>();
            if (leRend) leRend.material.color = Color.white;
            if (reRend) reRend.material.color = Color.white;

            // Größe der Augen in Weltmaßstab (kleine, runde Kugeln)
            float eyeWorldRadius = 0.08f;
            leftEye.transform.localScale = Vector3.one * (eyeWorldRadius * 2f);
            rightEye.transform.localScale = Vector3.one * (eyeWorldRadius * 2f);

            // Positionierung: Vorne am Körper ausrichten
            Bounds bodyBounds = bodyRenderer != null ? bodyRenderer.bounds : new Bounds(player.transform.position, Vector3.one);

            Vector3 frontDir = player.transform.forward;    // vorne
            Vector3 upDir = player.transform.up;            // oben
            Vector3 rightDir = player.transform.right;      // rechts

            // Offset-Werte (kannst du nach Geschmack anpassen)
            float forwardOffset = bodyBounds.extents.z + eyeWorldRadius * 0.5f; // etwas vor der Oberfläche
            float verticalOffset = bodyBounds.extents.y * 0.25f;                // leicht über der Mitte
            float horizontalSeparation = eyeWorldRadius * 1.8f;                 // Abstand zwischen Augen

            Vector3 eyeCenterBase = bodyBounds.center + frontDir * forwardOffset + upDir * verticalOffset;
            leftEye.transform.position = eyeCenterBase - rightDir * horizontalSeparation;
            rightEye.transform.position = eyeCenterBase + rightDir * horizontalSeparation;

            // Kamera erzeugen
            GameObject cameraObject = new GameObject("ThirdPersonCamera");
            Camera cam = cameraObject.AddComponent<Camera>();
            ThirdPersonCamera camScript = cameraObject.AddComponent<ThirdPersonCamera>();
            camScript.target = player.transform;
            
            // Kamera initial verschieben (Startposition); ThirdPersonCamera übernimmt danach Orbit
            cameraObject.transform.position = player.transform.position + new Vector3(0f, 2f, -5f);
            cameraObject.transform.LookAt(player.transform);

            // Kamera zur Hauptkamera machen (falls nötig)
            cam.tag = "MainCamera";
            Camera.main.enabled = true;
        }

        private static void CreateTerrain()
        {
            GameObject terrainObject = new GameObject("Terrain");
            terrainObject.AddComponent<MeshTerrainGenerator>();
        }
    }
}