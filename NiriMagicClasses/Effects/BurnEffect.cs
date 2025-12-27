using UnityEngine;
using UnboundLib;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Burn debuff that deals 10% of max HP per second
    /// Does not stack, but duration extends on reapplication
    /// </summary>
    public class BurnEffect : MonoBehaviour
    {
        private const float DAMAGE_PERCENT_PER_SECOND = 0.02f; // 2% of max HP per second
        private const float TICK_INTERVAL = 0.5f; // Damage ticks every 0.5 seconds

        private Player targetPlayer;
        private CharacterData targetData;
        private HealthHandler targetHealth;

        public float remainingDuration;
        private float tickTimer;
        private bool initialized = false;

        private GameObject burnVisualEffect;

        void Awake()
        {
            // Try to auto-initialize from parent
            targetPlayer = GetComponent<Player>();
            if (targetPlayer != null)
            {
                targetData = targetPlayer.data;
                targetHealth = targetPlayer.data?.healthHandler;
            }
        }

        public void Initialize(Player player, float duration)
        {
            targetPlayer = player;
            targetData = player.data;
            targetHealth = player.data.healthHandler;
            remainingDuration = duration;
            tickTimer = 0f;
            initialized = true;

            // Create visual effect (orange/red particles)
            CreateBurnVisual();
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

            if (targetPlayer == null || targetData == null || targetHealth == null)
            {
                Destroy(this);
                return;
            }

            remainingDuration -= Time.deltaTime;

            if (remainingDuration <= 0f)
            {
                RemoveBurn();
                return;
            }

            // Damage tick
            tickTimer += Time.deltaTime;
            if (tickTimer >= TICK_INTERVAL)
            {
                tickTimer = 0f;
                ApplyBurnDamage();
            }

            // Update visual position
            if (burnVisualEffect != null)
            {
                burnVisualEffect.transform.position = targetPlayer.transform.position;
            }
        }

        private void ApplyBurnDamage()
        {
            if (targetHealth == null || targetData == null || targetPlayer == null)
            {
                return;
            }

            float maxHealth = targetData.maxHealth;
            float damageAmount = maxHealth * DAMAGE_PERCENT_PER_SECOND * TICK_INTERVAL;

            // Apply damage
            targetHealth.CallTakeDamage(
                new Vector2(damageAmount, 0f),
                targetPlayer.transform.position,
                null, // No specific attacker player for DoT
                null,
                true
            );
        }

        private void CreateBurnVisual()
        {
            // Create a simple particle effect or colored aura
            burnVisualEffect = new GameObject("BurnEffect_Visual");
            burnVisualEffect.transform.SetParent(targetPlayer.transform);
            burnVisualEffect.transform.localPosition = Vector3.zero;

            // Add a simple sprite renderer for visual feedback
            var spriteRenderer = burnVisualEffect.AddComponent<SpriteRenderer>();
            spriteRenderer.color = new Color(1f, 0.3f, 0f, 0.5f); // Orange with transparency
            spriteRenderer.sortingOrder = 100;

            // Create a circular sprite
            var texture = new Texture2D(32, 32);
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), new Vector2(16, 16));
                    float alpha = distance < 16 ? (1f - distance / 16f) : 0f;
                    texture.SetPixel(x, y, new Color(1f, 0.3f, 0f, alpha * 0.3f));
                }
            }
            texture.Apply();

            spriteRenderer.sprite = Sprite.Create(
                texture,
                new Rect(0, 0, 32, 32),
                new Vector2(0.5f, 0.5f),
                32
            );

            // Add pulsing animation
            var pulser = burnVisualEffect.AddComponent<BurnVisualPulse>();
        }

        private void RemoveBurn()
        {
            if (burnVisualEffect != null)
            {
                Destroy(burnVisualEffect);
            }
            Destroy(this);
        }

        void OnDestroy()
        {
            if (burnVisualEffect != null)
            {
                Destroy(burnVisualEffect);
            }
        }
    }

    /// <summary>
    /// Simple pulsing animation for burn visual
    /// </summary>
    public class BurnVisualPulse : MonoBehaviour
    {
        private float pulseTimer = 0f;
        private SpriteRenderer spriteRenderer;

        void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        void Update()
        {
            pulseTimer += Time.deltaTime * 3f;
            float scale = 1f + Mathf.Sin(pulseTimer) * 0.2f;
            transform.localScale = Vector3.one * scale;
        }
    }
}
