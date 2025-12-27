using UnityEngine;
using System.Collections.Generic;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Detects and destroys enemy bullets using Physics2D.OverlapCircleAll
    /// No collider needed - players can pass through freely
    /// </summary>
    public class PrismBulletDetector : MonoBehaviour
    {
        private int ownerPlayerID;
        private float detectionRadius = 0.5f;
        private SpriteRenderer spriteRenderer;
        private Color originalColor = Color.white;
        private float flashTimer = 0f;
        private bool isFlashing = false;

        public void Initialize(PrismOrbital parentOrbital, int playerID)
        {
            ownerPlayerID = playerID;
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                originalColor = spriteRenderer.color;
            }
        }

        void FixedUpdate()
        {
            // Use Physics2D.OverlapCircleAll to detect bullets without physical collision
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, detectionRadius);

            foreach (var collider in colliders)
            {
                // Check if this is a projectile
                var projectile = collider.GetComponent<ProjectileHit>();
                if (projectile == null) continue;

                // Get the projectile's owner
                Player projectileOwner = null;
                try
                {
                    projectileOwner = projectile.ownPlayer;
                }
                catch (System.Exception)
                {
                    continue;
                }

                if (projectileOwner == null) continue;

                // Only block bullets from other players (enemy bullets)
                if (projectileOwner.playerID != ownerPlayerID)
                {
                    // Destroy the bullet
                    Destroy(collider.gameObject);
                    FlashPrism();
                }
            }
        }

        void Update()
        {
            UpdateFlash();
        }

        private void UpdateFlash()
        {
            if (isFlashing)
            {
                flashTimer -= Time.deltaTime;
                if (flashTimer <= 0f && spriteRenderer != null)
                {
                    spriteRenderer.color = originalColor;
                    isFlashing = false;
                }
            }
        }

        public void FlashPrism()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.yellow;
                flashTimer = 0.1f;
                isFlashing = true;
            }
        }
    }
}
