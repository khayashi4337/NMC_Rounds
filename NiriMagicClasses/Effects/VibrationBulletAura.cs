using UnityEngine;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Adds electric aura visual effect to bullets
    /// </summary>
    public class VibrationBulletAura : MonoBehaviour
    {
        private GameObject auraObject;
        private SpriteRenderer auraSpriteRenderer;
        private float pulseTimer = 0f;
        private float pulseSpeed = 8f;

        void Start()
        {
            CreateAura();
        }

        private void CreateAura()
        {
            auraObject = new GameObject("VibrationAura");
            auraObject.transform.SetParent(transform);
            auraObject.transform.localPosition = Vector3.zero;
            auraObject.transform.localRotation = Quaternion.identity;

            auraSpriteRenderer = auraObject.AddComponent<SpriteRenderer>();
            auraSpriteRenderer.sprite = CreateAuraSprite();
            auraSpriteRenderer.color = new Color(1f, 1f, 0.3f, 0.9f); // Electric yellow with high alpha
            auraSpriteRenderer.sortingOrder = 100; // In front of bullet for visibility

            // Make aura much larger than bullet for visibility
            auraObject.transform.localScale = Vector3.one * 2.5f;
        }

        private Sprite CreateAuraSprite()
        {
            // Create circular aura texture
            int size = 64;
            Texture2D texture = new Texture2D(size, size);
            Vector2 center = new Vector2(size / 2f, size / 2f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float maxDist = size / 2f;

                    if (distance < maxDist)
                    {
                        // Create gradient from center
                        float alpha = 1f - (distance / maxDist);
                        alpha = Mathf.Pow(alpha, 2f); // Softer falloff

                        // Add electric crackling effect
                        float noise = Mathf.PerlinNoise(x * 0.1f, y * 0.1f);
                        alpha *= (0.5f + noise * 0.5f);

                        texture.SetPixel(x, y, new Color(1f, 1f, 0.5f, alpha * 0.4f));
                    }
                    else
                    {
                        texture.SetPixel(x, y, Color.clear);
                    }
                }
            }

            texture.Apply();

            return Sprite.Create(
                texture,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                32
            );
        }

        void Update()
        {
            if (auraSpriteRenderer == null) return;

            // Pulsing effect - much more visible range
            pulseTimer += Time.deltaTime * pulseSpeed;
            float pulse = 0.7f + Mathf.Sin(pulseTimer) * 0.2f; // Range: 0.5-0.9

            auraSpriteRenderer.color = new Color(1f, 1f, 0.3f, pulse);

            // Slight rotation
            if (auraObject != null)
            {
                auraObject.transform.Rotate(Vector3.forward, 100f * Time.deltaTime);
            }
        }

        void OnDestroy()
        {
            if (auraObject != null)
            {
                Destroy(auraObject);
            }
        }
    }
}
