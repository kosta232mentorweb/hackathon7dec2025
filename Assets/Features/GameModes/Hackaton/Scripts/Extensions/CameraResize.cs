using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public static class CameraResize
    {
        public static void SetCameraSizeFor(HackatonLevel level, Camera camera)
        {
            if (level.TryGetComponent<HackatonCustomCameraSizeMonoComponent>(out var component))
            {
                camera.orthographicSize = component.CustomCameraSize;
                return;
            }
            
            var sprites = level.GetComponentsInChildren<SpriteRenderer>();
            var padding = 1f;
            var paddingY = 6.5f;
            
            if (sprites == null || sprites.Length == 0) return;

            // Get bounds that contain all sprites
            Bounds totalBounds = GetTotalBounds(sprites);

            // Calculate required camera size
            float cameraHeight = totalBounds.size.y * 0.5f + paddingY;
            float cameraWidth = totalBounds.size.x * 0.5f + padding;

            // Use the larger dimension to ensure everything fits
            float requiredSize = Mathf.Max(cameraHeight, cameraWidth / camera.aspect);

            camera.orthographicSize = requiredSize;
        }
        
        
        private static Bounds GetTotalBounds(SpriteRenderer[] sprites)
        {
            if (sprites.Length == 0) return new Bounds();

            Bounds bounds = sprites[0].bounds;
        
            for (int i = 1; i < sprites.Length; i++)
            {
                if (sprites[i] != null)
                {
                    bounds.Encapsulate(sprites[i].bounds);
                }
            }

            return bounds;
        }
    }
}