using UnityEngine;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Freeze debuff - immobilizes the player temporarily
    /// Reduces movement speed to 0 and prevents jumping
    /// </summary>
    public class FreezeEffect : MonoBehaviour
    {
        private Player targetPlayer;
        private CharacterStatModifiers targetStats;
        private float remainingDuration;
        private bool isApplied = false;
        private bool initialized = false;

        private float originalMovementSpeed;
        private int originalJumps;
        private GameObject iceVisual;

        void Awake()
        {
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
            CreateIceVisual();
        }

        public void ExtendDuration(float additionalTime)
        {
            remainingDuration += additionalTime;
        }

        void Update()
        {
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
            if (iceVisual != null)
            {
                iceVisual.transform.position = targetPlayer.transform.position;
            }
        }

        private void ApplyEffect()
        {
            if (isApplied || targetStats == null) return;

            // Store original values
            originalMovementSpeed = targetStats.movementSpeed;
            originalJumps = (int)targetStats.jump;

            // Freeze player
            targetStats.movementSpeed = 0f;
            targetStats.jump = 0;
            isApplied = true;
        }

        private void RemoveEffect()
        {
            if (!isApplied || targetStats == null) return;

            // Restore original values
            targetStats.movementSpeed = originalMovementSpeed;
            targetStats.jump = originalJumps;
            isApplied = false;

            if (iceVisual != null)
            {
                Destroy(iceVisual);
            }
        }

        private void CreateIceVisual()
        {
            iceVisual = new GameObject("FreezeEffect_Visual");
            iceVisual.transform.SetParent(targetPlayer.transform);
            iceVisual.transform.localPosition = Vector3.zero;

            var spriteRenderer = iceVisual.AddComponent<SpriteRenderer>();
            spriteRenderer.color = new Color(0.6f, 0.9f, 1f, 0.7f); // Light blue
            spriteRenderer.sortingOrder = 100;

            // Create ice block sprite
            var texture = new Texture2D(64, 64);
            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    float alpha = 0.6f;
                    if (x < 4 || x >= 60 || y < 4 || y >= 60)
                    {
                        alpha = 0.8f; // Brighter edges
                    }
                    texture.SetPixel(x, y, new Color(0.7f, 0.95f, 1f, alpha));
                }
            }
            texture.Apply();

            spriteRenderer.sprite = Sprite.Create(
                texture,
                new Rect(0, 0, 64, 64),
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
