using UnityEngine;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Component attached to bullet projectiles to transform them into bubbles
    /// - Disables gravity
    /// - Applies deceleration
    /// - Assigns random bubble type
    /// - Applies debuff on hit
    /// </summary>
    public class BubbleBullet : MonoBehaviour
    {
        private BubbleType bubbleType;
        private Player ownerPlayer;
        private Rigidbody2D rb;
        private ProjectileHit projectileHit;
        private bool hasHit = false;

        // Bubble physics
        private const float decelerationRate = 0.3f; // 30% speed loss per second
        private const float sizeMultiplier = 2f;      // Already applied by card

        public void Initialize(DeepOceanAttackData oceanData, Player owner)
        {
            ownerPlayer = owner;
            rb = GetComponent<Rigidbody2D>();
            projectileHit = GetComponent<ProjectileHit>();

            // Select random bubble type
            bubbleType = oceanData.GetRandomBubbleType();

            // Disable gravity
            if (rb != null)
            {
                rb.gravityScale = 0f;
            }

            // Set bubble color based on type
            SetBubbleColor();
        }

        void FixedUpdate()
        {
            if (rb != null && !hasHit)
            {
                // Apply deceleration
                rb.velocity *= (1f - decelerationRate * Time.fixedDeltaTime);
            }
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (hasHit) return;
            ApplyDebuff(collision.collider);
        }

        void OnTriggerEnter2D(Collider2D collision)
        {
            if (hasHit) return;
            ApplyDebuff(collision);
        }

        private void ApplyDebuff(Collider2D collision)
        {
            hasHit = true;

            // Get the target
            var player = collision.GetComponent<Player>();
            if (player == null) return;

            // Apply debuff based on bubble type
            switch (bubbleType)
            {
                case BubbleType.Normal:
                    // No debuff
                    break;

                case BubbleType.Freeze:
                    ApplyFreezeDebuff(player);
                    break;

                case BubbleType.Salt:
                    ApplySaltDebuff(player);
                    break;

                case BubbleType.Darkness:
                    ApplyDarknessDebuff(player);
                    break;

                case BubbleType.Erosion:
                    ApplyErosionDebuff(player);
                    break;
            }
        }

        private void ApplyFreezeDebuff(Player player)
        {
            // Use existing freeze effect from game
            var characterData = player.GetComponent<CharacterData>();
            if (characterData != null)
            {
                // Apply slow effect (2 seconds, -50% speed)
                var slowEffect = player.gameObject.GetComponent<BubbleEffect>();
                if (slowEffect == null)
                {
                    slowEffect = player.gameObject.AddComponent<BubbleEffect>();
                }
                slowEffect.ApplyFreeze(2f, 0.5f);
            }
        }

        private void ApplySaltDebuff(Player player)
        {
            // Apply continuous DoT (5 seconds, 5 DPS)
            var saltEffect = player.gameObject.GetComponent<BubbleEffect>();
            if (saltEffect == null)
            {
                saltEffect = player.gameObject.AddComponent<BubbleEffect>();
            }
            saltEffect.ApplySalt(5f, 5f, ownerPlayer);
        }

        private void ApplyDarknessDebuff(Player player)
        {
            // Apply vision reduction (3 seconds)
            var darknessEffect = player.gameObject.GetComponent<BubbleEffect>();
            if (darknessEffect == null)
            {
                darknessEffect = player.gameObject.AddComponent<BubbleEffect>();
            }
            darknessEffect.ApplyDarkness(3f);
        }

        private void ApplyErosionDebuff(Player player)
        {
            // Apply strong DoT (2 seconds, 20 DPS)
            var erosionEffect = player.gameObject.GetComponent<BubbleEffect>();
            if (erosionEffect == null)
            {
                erosionEffect = player.gameObject.AddComponent<BubbleEffect>();
            }
            erosionEffect.ApplyErosion(2f, 20f, ownerPlayer);
        }

        private void SetBubbleColor()
        {
            Color bubbleColor;

            switch (bubbleType)
            {
                case BubbleType.Normal:
                    bubbleColor = new Color(0.4f, 0.9f, 1f, 0.7f); // Light cyan
                    break;
                case BubbleType.Freeze:
                    bubbleColor = new Color(0.6f, 0.9f, 1f, 0.7f); // Light blue
                    break;
                case BubbleType.Salt:
                    bubbleColor = new Color(0.9f, 0.9f, 1f, 0.7f); // White-ish
                    break;
                case BubbleType.Darkness:
                    bubbleColor = new Color(0.2f, 0.3f, 0.5f, 0.8f); // Dark blue
                    break;
                case BubbleType.Erosion:
                    bubbleColor = new Color(0.3f, 0.5f, 0.7f, 0.8f); // Medium blue
                    break;
                default:
                    bubbleColor = new Color(0.4f, 0.9f, 1f, 0.7f);
                    break;
            }

            // Apply color to all renderers
            var spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
            foreach (var sr in spriteRenderers)
            {
                sr.color = bubbleColor;
            }

            var trailRenderers = GetComponentsInChildren<TrailRenderer>();
            foreach (var tr in trailRenderers)
            {
                tr.startColor = bubbleColor;
                tr.endColor = new Color(bubbleColor.r, bubbleColor.g, bubbleColor.b, 0f);
            }
        }
    }
}
