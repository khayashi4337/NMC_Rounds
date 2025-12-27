using UnityEngine;
using System.Collections.Generic;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Rainbow beam projectile spawned from prism reflections
    /// </summary>
    public class RainbowBeam : MonoBehaviour
    {
        private Vector3 direction;
        private Color beamColor;
        private float damage;
        private float damagePercent; // Percentage of target's max HP
        private float duration;
        private float speed;
        private int ownerPlayerID;
        private bool applyBurn;

        private float lifetime = 0f;
        private HashSet<int> hitPlayers = new HashSet<int>();
        private LineRenderer lineRenderer;

        public void Initialize(Vector3 dir, Color color, float dmg, float dur, float spd, int playerID, bool applyBurn = false, float damagePercent = 0f)
        {
            direction = dir.normalized;
            beamColor = color;
            damage = dmg;
            this.damagePercent = damagePercent;
            duration = dur;
            speed = spd;
            ownerPlayerID = playerID;
            this.applyBurn = applyBurn;

            lineRenderer = GetComponent<LineRenderer>();
        }

        void Update()
        {
            lifetime += Time.deltaTime;

            if (lifetime >= duration)
            {
                Destroy(gameObject);
                return;
            }

            // Move beam forward
            transform.position += direction * speed * Time.deltaTime;

            // Update line renderer
            if (lineRenderer != null)
            {
                Vector3 endPos = transform.position + direction * 50f;
                lineRenderer.SetPosition(0, transform.position);
                lineRenderer.SetPosition(1, endPos);

                // Fade out over time
                float alpha = 1f - (lifetime / duration);
                lineRenderer.startColor = new Color(beamColor.r, beamColor.g, beamColor.b, alpha);
                lineRenderer.endColor = new Color(beamColor.r, beamColor.g, beamColor.b, 0f);
            }

            // Check for hits with raycast
            CheckForHits();
        }

        private void CheckForHits()
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, direction, speed * Time.deltaTime);

            foreach (var hit in hits)
            {
                if (hit.collider == null) continue;

                // Try to find player
                var player = hit.collider.GetComponent<Player>();
                if (player == null)
                {
                    player = hit.collider.GetComponentInParent<Player>();
                }

                if (player != null && player.playerID != ownerPlayerID)
                {
                    // Don't hit the same player twice with the same beam
                    if (hitPlayers.Contains(player.playerID)) continue;

                    hitPlayers.Add(player.playerID);

                    // Apply damage
                    var healthHandler = player.data.healthHandler;
                    if (healthHandler != null)
                    {
                        // Calculate damage based on percentage of max HP if damagePercent is set
                        float actualDamage = damage;
                        if (damagePercent > 0f)
                        {
                            actualDamage = player.data.maxHealth * damagePercent;
                        }

                        healthHandler.CallTakeDamage(
                            new Vector2(actualDamage, 0f),
                            hit.point,
                            null,
                            null,
                            true
                        );

                        // Apply burn effect if enabled
                        if (applyBurn)
                        {
                            var existing = player.GetComponent<BurnEffect>();
                            if (existing != null)
                            {
                                existing.ExtendDuration(3f);
                            }
                            else
                            {
                                var burn = player.gameObject.AddComponent<BurnEffect>();
                                burn.Initialize(player, 3f);
                            }
                        }
                    }
                }
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            // Also handle trigger-based collision
            var player = other.GetComponent<Player>();
            if (player == null)
            {
                player = other.GetComponentInParent<Player>();
            }

            if (player != null && player.playerID != ownerPlayerID && !hitPlayers.Contains(player.playerID))
            {
                hitPlayers.Add(player.playerID);

                var healthHandler = player.data.healthHandler;
                if (healthHandler != null)
                {
                    // Calculate damage based on percentage of max HP if damagePercent is set
                    float actualDamage = damage;
                    if (damagePercent > 0f)
                    {
                        actualDamage = player.data.maxHealth * damagePercent;
                    }

                    healthHandler.CallTakeDamage(
                        new Vector2(actualDamage, 0f),
                        transform.position,
                        null,
                        null,
                        true
                    );

                    // Apply burn effect if enabled
                    if (applyBurn)
                    {
                        var existing = player.GetComponent<BurnEffect>();
                        if (existing != null)
                        {
                            existing.ExtendDuration(3f);
                        }
                        else
                        {
                            var burn = player.gameObject.AddComponent<BurnEffect>();
                            burn.Initialize(player, 3f);
                        }
                    }
                }
            }
        }
    }
}
