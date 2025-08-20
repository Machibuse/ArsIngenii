using UnityEngine;

namespace ArsIngenii
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class MeshTerrainGenerator : MonoBehaviour
    {
        /// <summary>
        /// Represents the width of the terrain grid in units.
        /// Number of tiles in x direction 
        /// </summary>
        public int width = 100;

        /// <summary>
        /// Represents the depth of the terrain grid in units.
        /// Number of tiles in the z direction.
        /// </summary>
        public int depth = 100;

        /// <summary>
        /// Determines the level of detail for terrain generation. User for perlin noise.
        /// </summary>
        public float scale = 10f;

        /// <summary>
        /// Determines the height amplification factor applied to terrain vertices.
        /// A higher value results in more pronounced elevation changes on the terrain.
        /// A value of 25 means, the height goes from 0 to 25.
        /// </summary>
        /// <remarks>
        /// In some cases height may be -0,1 or 25.1 fora value of 25
        /// </remarks>
        public float heightMultiplier = 10f;

        private Mesh mesh;

        void Start()
        {
            AssignMaterial();
            Init();
        }

        void AssignMaterial()
        {
            // Neues Standard-Material mit Unitys Standard-Shader
            Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.color = Color.green;

            GetComponent<MeshRenderer>().material = mat;
        }

        void Init()
        {
            Vector3[] vertices = new Vector3[(width + 1) * (depth + 1)];
            int[] triangles = new int[width * depth * 6];
            Vector2[] uvs = new Vector2[vertices.Length];

            // Vertex-Berechnung
            for (int z = 0, i = 0; z <= depth; z++)
            {
                for (int x = 0; x <= width; x++, i++)
                {
                    float y = Mathf.PerlinNoise(x * 1f / scale, z * 1f / scale) * heightMultiplier;
                    vertices[i] = new Vector3(x, y, z);
                    uvs[i] = new Vector2((float)x / width, (float)z / depth);
                }
            }

            // Triangle-Berechnung
            for (int z = 0, vert = 0, tris = 0; z < depth; z++, vert++)
            {
                for (int x = 0; x < width; x++, vert++, tris += 6)
                {
                    triangles[tris + 0] = vert;
                    triangles[tris + 1] = vert + width + 1;
                    triangles[tris + 2] = vert + 1;

                    triangles[tris + 3] = vert + 1;
                    triangles[tris + 4] = vert + width + 1;
                    triangles[tris + 5] = vert + width + 2;
                }
            }

            // Mesh zusammenbauen
            mesh = new Mesh();
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.uv = uvs;
            mesh.RecalculateNormals();

            GetComponent<MeshFilter>().mesh = mesh;
            
            MeshCollider collider = gameObject.AddComponent<MeshCollider>();
            collider.sharedMesh = mesh;
        }
    }
}