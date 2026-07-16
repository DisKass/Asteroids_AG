using UnityEngine;

namespace Asteroids.Views
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class ShaderWrapVisuals : MonoBehaviour
    {
        [Tooltip("Assign the Material containing the SeamlessWrapShader here.")]
        public Material wrapMaterialTemplate;

        private GameObject wrapRendererObj;
        private Camera mainCamera;
        
        private void Start()
        {
            SpriteRenderer mainRenderer = GetComponent<SpriteRenderer>();
            mainCamera = Camera.main;

            if (wrapMaterialTemplate == null || mainRenderer.sprite == null)
            {
                Debug.LogError("ShaderWrapVisuals: Missing material template or sprite!");
                return;
            }

            // Hide the original renderer
            mainRenderer.enabled = false;

            // Create a child object to hold our 9-quad mesh
            wrapRendererObj = new GameObject("SeamlessWrapMesh");
            wrapRendererObj.transform.SetParent(transform, false);
            
            MeshFilter meshFilter = wrapRendererObj.AddComponent<MeshFilter>();
            MeshRenderer meshRenderer = wrapRendererObj.AddComponent<MeshRenderer>();
            
            Material matInstance = new Material(wrapMaterialTemplate);
            matInstance.SetTexture("_MainTex", mainRenderer.sprite.texture);
            matInstance.SetColor("_Color", mainRenderer.color);
            
            // Calculate screen bounds once (assuming fixed camera size)
            float screenHeight;
            if (mainCamera.orthographic)
            {
                screenHeight = mainCamera.orthographicSize * 2f;
            }
            else
            {
                float distance = Mathf.Abs(mainCamera.transform.position.z);
                screenHeight = 2.0f * distance * Mathf.Tan(mainCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            }
            
            float screenWidth = screenHeight * mainCamera.aspect;
            matInstance.SetVector("_ScreenBounds", new Vector4(screenWidth, screenHeight, 0, 0));
            
            meshRenderer.sharedMaterial = matInstance;
            meshRenderer.sortingLayerID = mainRenderer.sortingLayerID;
            meshRenderer.sortingOrder = mainRenderer.sortingOrder;

            // Generate the 9-Quad Mesh
            meshFilter.mesh = GenerateWrapMesh(mainRenderer.sprite);
        }

        private Mesh GenerateWrapMesh(Sprite sprite)
        {
            Mesh mesh = new Mesh();
            mesh.name = "9QuadWrapMesh";

            Vector3[] vertices = new Vector3[36];
            Vector2[] uvs = new Vector2[36];
            Vector2[] uv2s = new Vector2[36]; // grid offsets
            int[] triangles = new int[54];

            // Calculate base quad size considering pivot
            float ppu = sprite.pixelsPerUnit;
            float pivotX = sprite.pivot.x / ppu;
            float pivotY = sprite.pivot.y / ppu;
            float width = sprite.rect.width / ppu;
            float height = sprite.rect.height / ppu;
            
            Vector3[] baseVerts = {
                new Vector3(-pivotX, -pivotY, 0),
                new Vector3(-pivotX, height - pivotY, 0),
                new Vector3(width - pivotX, height - pivotY, 0),
                new Vector3(width - pivotX, -pivotY, 0)
            };

            // Get UVs mapped to the sprite texture rect
            Rect texRect = sprite.textureRect;
            float texW = sprite.texture.width;
            float texH = sprite.texture.height;
            Vector2[] baseUVs = {
                new Vector2(texRect.xMin / texW, texRect.yMin / texH),
                new Vector2(texRect.xMin / texW, texRect.yMax / texH),
                new Vector2(texRect.xMax / texW, texRect.yMax / texH),
                new Vector2(texRect.xMax / texW, texRect.yMin / texH)
            };

            int vIndex = 0;
            int tIndex = 0;

            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    Vector2 gridOffset = new Vector2(x, y);

                    // Add 4 vertices for this quad
                    for (int i = 0; i < 4; i++)
                    {
                        vertices[vIndex + i] = baseVerts[i];
                        uvs[vIndex + i] = baseUVs[i];
                        uv2s[vIndex + i] = gridOffset; // encode grid offset in UV2!
                    }

                    // Add 6 triangle indices
                    triangles[tIndex + 0] = vIndex + 0;
                    triangles[tIndex + 1] = vIndex + 1;
                    triangles[tIndex + 2] = vIndex + 2;
                    triangles[tIndex + 3] = vIndex + 0;
                    triangles[tIndex + 4] = vIndex + 2;
                    triangles[tIndex + 5] = vIndex + 3;

                    vIndex += 4;
                    tIndex += 6;
                }
            }

            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.uv2 = uv2s;
            mesh.triangles = triangles;
            
            // Expand bounds so they don't get culled when the main ship is off-screen
            mesh.bounds = new Bounds(Vector3.zero, new Vector3(1000, 1000, 1000));

            return mesh;
        }

        private void OnDestroy()
        {
            if (wrapRendererObj != null)
            {
                MeshFilter mf = wrapRendererObj.GetComponent<MeshFilter>();
                if (mf != null && mf.mesh != null)
                {
                    Destroy(mf.mesh);
                }
                
                MeshRenderer mr = wrapRendererObj.GetComponent<MeshRenderer>();
                if (mr != null && mr.sharedMaterial != null)
                {
                    Destroy(mr.sharedMaterial);
                }
            }
        }
    }
}
