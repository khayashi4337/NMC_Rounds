using UnityEngine;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Wet debuff - reduces movement speed
    /// </summary>
    public class WetEffect : MonoBehaviour
    {
        private Player targetPlayer;
        private CharacterStatModifiers targetStats;
        private float remainingDuration;
        private float speedReduction = 0.7f; // 30% reduction (multiply by 0.7)
        private bool isApplied = false;
        private bool initialized = false;
        private GameObject wetVisual;

        void Awake()
        {
            // Try to auto-initialize from parent
            targetPlayer = GetComponent<Player>();
            if (targetPlayer != null)
            {
                targetStats = targetPlayer.data?.stats;
            }
        }

        public void Initialize(Player player, float duration)
        {
            targetPlayer = player;
            targetStats = player.data.stats;
            remainingDuration = duration;
            initialized = true;

            ApplyEffect();
            CreateWetVisual();
        }

        public void ExtendDuration(float additionalTime)
        {
            remainingDuration += additionalTime;
        }

        void Update()
        {
            // Don't run until initialized
            if (!initialized)
            {
                return;
            }

            if (targetPlayer == null || targetStats == null)
            {
                RemoveEffect();
                Destroy(this);
                return;
            }

            remainingDuration -= Time.deltaTime;

            if (remainingDuration <= 0f)
            {
                RemoveEffect();
                Destroy(this);
            }

            // Update visual position
            if (wetVisual != null)
            {
                wetVisual.transform.position = targetPlayer.transform.position;
            }
        }

        private void ApplyEffect()
        {
            if (isApplied || targetStats == null) return;

            targetStats.movementSpeed *= speedReduction;
            isApplied = true;
        }

        private void RemoveEffect()
        {
            if (!isApplied || targetStats == null) return;

            targetStats.movementSpeed /= speedReduction;
            isApplied = false;

            if (wetVisual != null)
            {
                Destroy(wetVisual);
            }
        }

        private void CreateWetVisual()
        {
            wetVisual = new GameObject("WetEffect_Visual");
            wetVisual.transform.SetParent(targetPlayer.transform);
            wetVisual.transform.localPosition = Vector3.zero;

            var spriteRenderer = wetVisual.AddComponent<SpriteRenderer>();
            spriteRenderer.color = new Color(0.2f, 0.5f, 1f, 0.6f); // Blue with transparency
            spriteRenderer.sortingOrder = 100;

            // Create water droplet sprite
            var texture = new Texture2D(48, 48);
            for (int y = 0; y < 48; y++)
            {
                for (int x = 0; x < 48; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), new Vector2(24, 24));
                    float alpha = distance < 20 ? (1f - distance / 20f) * 0.6f : 0f;
                    texture.SetPixel(x, y, new Color(0.3f, 0.6f, 1f, alpha));
                }
            }
            texture.Apply();

            spriteRenderer.sprite = Sprite.Create(
                texture,
                new Rect(0, 0, 48, 48),
                new Vector2(0.5f, 0.5f),
                32
            );
        }

        void OnDestroy()
        {
            RemoveEffect();
        }
    }
}
