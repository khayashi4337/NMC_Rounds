using UnityEngine;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Shared visual assets and helper methods for plasma effects
    /// Reduces overhead by caching sprites and providing reusable visual effects
    /// </summary>
    public static class PlasmaVisuals
    {
        private static Sprite circleSprite;
        private static Sprite largeCircleSprite;
        private static Sprite barSprite;
        private static Material plasmaMaterial;

        // Cached sprites - created once and reused
        public static Sprite CircleSprite
        {
            get
            {
                if (circleSprite == null)
                {
                    circleSprite = CreateCircleSprite();
                }
                return circleSprite;
            }
        }

        // High resolution sprite for large damage fields
        public static Sprite LargeCircleSprite
        {
            get
            {
                if (largeCircleSprite == null)
                {
                    largeCircleSprite = CreateLargeCircleSprite();
                }
                return largeCircleSprite;
            }
        }

        public static Sprite BarSprite
        {
            get
            {
                if (barSprite == null)
                {
                    barSprite = CreateBarSprite();
                }
                return barSprite;
            }
        }

        public static Material PlasmaMaterial
        {
            get
            {
                if (plasmaMaterial == null)
                {
                    plasmaMaterial = new Material(Shader.Find("Sprites/Default"));
                }
                return plasmaMaterial;
            }
        }

        // Color palette for different charge levels
        public static Color GetChargeColor(int level)
        {
            switch (level)
            {
                case 0: return new Color(0.2f, 0.4f, 0.6f); // Dim blue
                case 1: return new Color(0.3f, 0.6f, 1f);   // Light blue
                case 2: return new Color(0.3f, 0.7f, 1f);   // Bright light blue
                case 3: return new Color(0.2f, 0.5f, 1f);   // Blue
                case 4: return new Color(0.4f, 0.4f, 1f);   // Blue-purple
                case 5: return new Color(0.6f, 0.3f, 1f);   // Purple
                case 6: return new Color(0.7f, 0.2f, 1f);   // Bright purple
                case 7: return new Color(0.9f, 0.95f, 1f);  // White-blue
                default: return new Color(0.2f, 0.5f, 1f);
            }
        }

        // Enhanced circle sprite with soft edges (64x64 for small effects)
        private static Sprite CreateCircleSprite()
        {
            Texture2D texture = new Texture2D(64, 64);
            Color[] pixels = new Color[64 * 64];

            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    float dx = (x - 32f) / 32f;
                    float dy = (y - 32f) / 32f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    // Soft falloff for better visuals
                    if (dist < 0.8f)
                    {
                        pixels[y * 64 + x] = Color.white;
                    }
                    else if (dist < 1.0f)
                    {
                        // Smooth edge
                        float alpha = 1f - ((dist - 0.8f) / 0.2f);
                        pixels[y * 64 + x] = new Color(1f, 1f, 1f, alpha);
                    }
                    else
                    {
                        pixels[y * 64 + x] = Color.clear;
                    }
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
        }

        // High resolution circle sprite (256x256 for large damage fields)
        private static Sprite CreateLargeCircleSprite()
        {
            int size = 256;
            Texture2D texture = new Texture2D(size, size);
            Color[] pixels = new Color[size * size];

            float center = size / 2f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - center) / center;
                    float dy = (y - center) / center;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    // Soft falloff for better visuals
                    if (dist < 0.85f)
                    {
                        pixels[y * size + x] = Color.white;
                    }
                    else if (dist < 1.0f)
                    {
                        // Smooth edge
                        float alpha = 1f - ((dist - 0.85f) / 0.15f);
                        pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                    }
                    else
                    {
                        pixels[y * size + x] = Color.clear;
                    }
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        private static Sprite CreateBarSprite()
        {
            Texture2D texture = new Texture2D(16, 16);
            Color[] pixels = new Color[16 * 16];

            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f));
        }

        // Create enhanced explosion effect with particles
        public static void CreateExplosionEffect(Vector3 position, float radius, Color color)
        {
            // Main explosion ring
            GameObject explosion = new GameObject("PlasmaExplosion");
            explosion.transform.position = position;

            var spriteRenderer = explosion.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = CircleSprite;
            spriteRenderer.color = color;
            spriteRenderer.sortingOrder = 10;
            explosion.transform.localScale = Vector3.zero;

            var animator = explosion.AddComponent<ExplosionAnimator>();
            animator.Initialize(radius, color);
        }

        // Helper component for explosion animation
        private class ExplosionAnimator : MonoBehaviour
        {
            private float radius;
            private Color baseColor;
            private float elapsed = 0f;
            private const float duration = 0.4f;
            private SpriteRenderer mainRenderer;
            private GameObject innerRing;

            public void Initialize(float explosionRadius, Color color)
            {
                radius = explosionRadius;
                baseColor = color;
                mainRenderer = GetComponent<SpriteRenderer>();

                // Create inner bright core
                innerRing = new GameObject("InnerRing");
                innerRing.transform.SetParent(transform);
                innerRing.transform.localPosition = Vector3.zero;

                var innerRenderer = innerRing.AddComponent<SpriteRenderer>();
                innerRenderer.sprite = CircleSprite;
                innerRenderer.color = new Color(1f, 1f, 1f, 0.9f);
                innerRenderer.sortingOrder = 11;
            }

            void Update()
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                if (t >= 1f)
                {
                    Destroy(gameObject);
                    return;
                }

                // Outer ring expansion
                transform.localScale = Vector3.one * radius * t;
                Color outerColor = baseColor;
                outerColor.a = 0.8f * (1f - t);
                mainRenderer.color = outerColor;

                // Inner ring expansion (slower)
                if (innerRing != null)
                {
                    float innerT = Mathf.Clamp01(t * 0.7f);
                    innerRing.transform.localScale = Vector3.one * (0.5f + innerT * 0.5f);

                    var innerRenderer = innerRing.GetComponent<SpriteRenderer>();
                    Color innerColor = Color.Lerp(Color.white, baseColor, innerT);
                    innerColor.a = 0.9f * (1f - t);
                    innerRenderer.color = innerColor;
                }
            }
        }

        // Create pulsing damage zone visual for trail zones with fadeout
        public static GameObject CreatePulsingZone(Vector3 position, float radius, Color color, float duration)
        {
            GameObject zone = new GameObject("PulsingZone");
            zone.transform.position = position;

            var renderer = zone.AddComponent<SpriteRenderer>();
            renderer.sprite = CircleSprite;
            renderer.color = color;
            renderer.sortingOrder = -1;
            zone.transform.localScale = Vector3.one * radius;

            var pulser = zone.AddComponent<PulsingEffect>();
            pulser.Initialize(color, duration, true); // Enable fadeout

            return zone;
        }

        // Create static damage field (no pulsing, no animation) for level 7 with fadeout
        public static GameObject CreateStaticDamageField(Vector3 position, float radius, Color color, float duration)
        {
            GameObject field = new GameObject("StaticDamageField");
            field.transform.position = position;

            var renderer = field.AddComponent<SpriteRenderer>();
            renderer.sprite = LargeCircleSprite; // Use high-resolution sprite for better quality
            renderer.color = color;
            renderer.sortingOrder = -1;
            field.transform.localScale = Vector3.one * radius;

            // Add fadeout effect only (no pulsing)
            var fader = field.AddComponent<PulsingEffect>();
            fader.Initialize(color, duration, false); // No pulsing, only fadeout

            return field;
        }

        // Helper component for pulsing animation with fadeout
        private class PulsingEffect : MonoBehaviour
        {
            private Color baseColor;
            private float lifetime;
            private float fadeStartTime;
            private float creationTime;
            private SpriteRenderer renderer;
            private bool enablePulsing;
            private const float fadeOutDuration = 0.5f; // Fadeout over last 0.5 seconds

            public void Initialize(Color color, float duration, bool pulsing)
            {
                baseColor = color;
                lifetime = duration;
                enablePulsing = pulsing;
                renderer = GetComponent<SpriteRenderer>();
                creationTime = Time.time;
                fadeStartTime = creationTime + lifetime - fadeOutDuration;
            }

            void Update()
            {
                float elapsed = Time.time - creationTime;
                float alpha = baseColor.a;

                // Apply pulsing if enabled
                if (enablePulsing && Time.time < fadeStartTime)
                {
                    float pulse = Mathf.Sin(Time.time * 5f) * 0.5f + 0.5f;
                    alpha *= (0.5f + pulse * 0.5f);
                }

                // Apply fadeout in last 0.5 seconds
                if (Time.time >= fadeStartTime)
                {
                    float fadeProgress = (Time.time - fadeStartTime) / fadeOutDuration;
                    alpha *= (1f - fadeProgress);
                }

                Color color = baseColor;
                color.a = alpha;
                renderer.color = color;
            }
        }
    }
}
