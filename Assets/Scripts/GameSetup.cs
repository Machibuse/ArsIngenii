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
            
            Rigidbody rb = player.AddComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeRotation; // damit die Figur nicht kippt

            player.AddComponent<PlayerController>();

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