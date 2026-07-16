using UnityEngine;

namespace Asteroids.Views
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class SeamlessWrapVisuals : MonoBehaviour
    {
        private Transform[] ghosts = new Transform[8];
        private SpriteRenderer mainRenderer;
        private SpriteRenderer[] ghostRenderers = new SpriteRenderer[8];
        
        private void Awake()
        {
            mainRenderer = GetComponent<SpriteRenderer>();
            
            for (int i = 0; i < 8; i++)
            {
                var ghostObj = new GameObject($"Ghost_{i}");
                ghostObj.transform.SetParent(transform, false);
                var ghostRenderer = ghostObj.AddComponent<SpriteRenderer>();
                
                // Copy static sprite properties
                ghostRenderer.sortingLayerID = mainRenderer.sortingLayerID;
                ghostRenderer.sortingOrder = mainRenderer.sortingOrder;
                ghostRenderer.material = mainRenderer.material;
                
                ghosts[i] = ghostObj.transform;
                ghostRenderers[i] = ghostRenderer;
            }
        }

        private void LateUpdate()
        {
            Camera cam = Camera.main;
            if (cam == null) return;

            float height = cam.orthographicSize * 2f;
            float width = height * cam.aspect;

            Vector3[] offsets = new Vector3[]
            {
                new Vector3(width, 0, 0),
                new Vector3(-width, 0, 0),
                new Vector3(0, height, 0),
                new Vector3(0, -height, 0),
                new Vector3(width, height, 0),
                new Vector3(-width, height, 0),
                new Vector3(width, -height, 0),
                new Vector3(-width, -height, 0),
            };

            for (int i = 0; i < 8; i++)
            {
                // Set world position and rotation independently of parent
                ghosts[i].position = transform.position + offsets[i];
                ghosts[i].rotation = transform.rotation;
                
                // Sync dynamic sprite properties
                ghostRenderers[i].sprite = mainRenderer.sprite;
                ghostRenderers[i].color = mainRenderer.color;
                ghostRenderers[i].enabled = mainRenderer.enabled;
            }
        }
    }
}
