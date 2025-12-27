using UnityEngine;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Stone obstacle created at bullet impact location
    /// Blocks movement and bullets for a limited duration
    /// </summary>
    public class StoneObstacle : MonoBehaviour
    {
        private float duration;
        private float lifetime = 0f;
        private SpriteRenderer spriteRenderer;
        private CircleCollider2D obstacleCollider;

        public void Initialize(Vector3 position, float radius, float obstacleDuration)
        {
            transform.position = position;
            duration = obstacleDuration;

            CreateVisual(radius);
            CreateCollider(radius);
        }

        private void CreateVisual(float radius)
        {
            // Create stone sprite
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = CreateStoneSprite();
            spriteRenderer.color = new Color(0.5f, 0.5f, 0.5f, 0.9f); // Gray stone
            spriteRenderer.sortingOrder = 10;

            // Set size based on radius
            transform.localScale = Vector3.one * (radius * 2f);
        }

        private Sprite CreateStoneSprite()
        {
            int size = 64;
            Texture2D texture = new Texture2D(size, size);
            Vector2 center = new Vector2(size / 2f, size / 2f);
            float radius = size / 2f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);

                    if (distance < radius)
                    {
                        // Stone texture with some variation
                        float noise = Mathf.PerlinNoise(x * 0.1f, y * 0.1f);
                        float brightness = 0.4f + noise * 0.3f;

                        // Edge darkening
                        float edgeFactor = 1f - (distance / radius);
                        brightness *= 0.7f + edgeFactor * 0.3f;

                        texture.SetPixel(x, y, new Color(brightness, brightness, brightness, 1f));
                    }
                    else
                    {
                        texture.SetPixel(x, y, Color.clear);
                    }
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private void CreateCollider(float radius)
        {
            // Create physical collider that blocks movement and bullets
            obstacleCollider = gameObject.AddComponent<CircleCollider2D>();
            obstacleCollider.radius = radius;
            obstacleCollider.isTrigger = false; // Solid obstacle
        }

        void Update()
        {
            lifetime += Time.deltaTime;

            // Fade out in last second
            if (lifetime > duration - 1f)
            {
                float fadeAlpha = 1f - (lifetime - (duration - 1f));
                if (spriteRenderer != null)
                {
                    Color color = spriteRenderer.color;
                    color.a = fadeAlpha * 0.9f;
                    spriteRenderer.color = color;
                }
            }

            // Destroy after duration
            if (lifetime >= duration)
            {
                Destroy(gameObject);
            }
        }
    }
}
