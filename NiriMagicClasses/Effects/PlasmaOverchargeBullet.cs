using UnityEngine;
using System.Collections;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Bullet component for overcharged plasma shots
    /// Applies effects based on charge level
    /// Optimized with cached sprites and reduced overhead
    /// </summary>
    public class PlasmaOverchargeBullet : MonoBehaviour
    {
        public int chargeLevel = 0;
        private ProjectileHit projectileHit;
        private bool hasExploded = false;
        private Player ownerPlayer;
        private float spawnTime;

        // Trail settings
        private const float trailSpawnInterval = 0.05f;
        private const float trailSpawnDelay = 0.1f;

        // Visual trail
        private TrailRenderer trailRenderer;
        private Rigidbody2D rb;

        void Start()
        {
            projectileHit = GetComponent<ProjectileHit>();
            rb = GetComponent<Rigidbody2D>();
            spawnTime = Time.time;

            if (projectileHit != null)
            {
                ownerPlayer = projectileHit.ownPlayer;
            }

            if (chargeLevel >= 3)
            {
                // Super speed boost for level 3+
                StartCoroutine(ApplySpeedBoost());

                // Add enhanced trail
                AddTrailEffect();
            }

            if (chargeLevel >= 5)
            {
                // Start spawning trail zones after delay
                StartCoroutine(SpawnTrailBullets());
            }
        }

        void Update()
        {
            // Check if projectile has been destroyed by collision
            if (projectileHit == null && !hasExploded && chargeLevel > 0)
            {
                TriggerChargeEffects(transform.position);
            }
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (hasExploded) return;

            TriggerChargeEffects(transform.position);
        }

        void OnTriggerEnter2D(Collider2D collision)
        {
            // Trigger explosion on any collision with non-projectile objects
            if (hasExploded) return;
            if (collision.GetComponent<ProjectileHit>() != null) return; // Ignore other projectiles

            // Check if it's a wall or player
            if (collision.gameObject.layer == LayerMask.NameToLayer("Default") ||
                collision.GetComponent<Player>() != null ||
                collision.GetComponent<HealthHandler>() != null)
            {
                TriggerChargeEffects(transform.position);
            }
        }

        void OnDestroy()
        {
            if (!hasExploded && chargeLevel > 0)
            {
                TriggerChargeEffects(transform.position);
            }

            // Trail zones are now independent and auto-destroy themselves
        }

        private void TriggerChargeEffects(Vector3 position)
        {
            if (hasExploded || chargeLevel == 0) return;
            hasExploded = true;

            // Level 1-2: Explosion
            if (chargeLevel >= 1)
            {
                CreateExplosion(position, GetExplosionRadius());
            }

            // Level 7: Damage field
            if (chargeLevel >= 7)
            {
                CreateDamageField(position);
            }
        }

        private float GetExplosionRadius()
        {
            // Explosion radius scales with charge level - larger explosions
            // Level 1: 2.5, Level 2: 3.0, Level 3: 3.5, Level 4: 4.0, etc.
            return 2.0f + (chargeLevel * 0.5f);
        }

        private void CreateExplosion(Vector3 position, float radius)
        {
            // Use enhanced explosion effect from PlasmaVisuals
            Color explosionColor = PlasmaVisuals.GetChargeColor(chargeLevel);
            explosionColor.a = 0.8f;
            PlasmaVisuals.CreateExplosionEffect(position, radius, explosionColor);

            // Damage nearby enemies
            Collider2D[] hits = Physics2D.OverlapCircleAll(position, radius);
            foreach (var hit in hits)
            {
                var healthHandler = hit.GetComponent<HealthHandler>();
                if (healthHandler != null && projectileHit != null)
                {
                    // Damage everyone including owner
                    healthHandler.TakeDamage(new Vector2(0, 0), position, null, projectileHit.ownPlayer);
                }
            }
        }

        private IEnumerator ApplySpeedBoost()
        {
            // Wait for projectile to initialize
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();

            if (rb != null)
            {
                rb.velocity *= 3f; // Triple speed
            }
        }

        private void AddTrailEffect()
        {
            trailRenderer = gameObject.AddComponent<TrailRenderer>();
            trailRenderer.time = 0.5f;
            trailRenderer.startWidth = 0.4f;
            trailRenderer.endWidth = 0.05f;
            trailRenderer.material = PlasmaVisuals.PlasmaMaterial;

            // Enhanced color based on charge level
            Color trailColor = PlasmaVisuals.GetChargeColor(chargeLevel);
            trailRenderer.startColor = trailColor;
            trailRenderer.endColor = new Color(trailColor.r, trailColor.g, trailColor.b, 0f);

            // Add glow effect for higher levels
            if (chargeLevel >= 5)
            {
                trailRenderer.startWidth = 0.5f;
            }
        }

        private IEnumerator SpawnTrailBullets()
        {
            // Wait for initial delay to avoid collision with main bullet
            yield return new WaitForSeconds(trailSpawnDelay);

            Vector3 lastPosition = transform.position;

            while (gameObject != null && !hasExploded)
            {
                yield return new WaitForSeconds(trailSpawnInterval);

                // Only spawn if enough time has passed since bullet spawn
                if (Time.time - spawnTime >= trailSpawnDelay)
                {
                    // Spawn slightly behind the current position
                    Vector3 spawnPosition = lastPosition;
                    lastPosition = transform.position;

                    if (chargeLevel >= 5 && chargeLevel < 7)
                    {
                        // Spawn damage zone at previous position (behind bullet)
                        CreateMiniBullet(spawnPosition);
                    }
                    else if (chargeLevel >= 7)
                    {
                        // Spawn damage zone at previous position
                        CreateTrailDamageZone(spawnPosition);
                    }
                }
                else
                {
                    // Update last position even before spawning starts
                    lastPosition = transform.position;
                }
            }
        }

        private void CreateMiniBullet(Vector3 position)
        {
            // Create small trail zone with pulsing effect (radius 0.6 for visual, 0.3 for damage)
            Color zoneColor = PlasmaVisuals.GetChargeColor(chargeLevel);
            zoneColor.a = 0.6f;
            GameObject miniZone = PlasmaVisuals.CreatePulsingZone(position, 0.6f, zoneColor, 1.5f);
            miniZone.name = "PlasmaTrailDamageZone";

            // Add damage component
            var damageComponent = miniZone.AddComponent<PlasmaTrailZoneDamage>();
            damageComponent.damagePerSecond = 40f;
            damageComponent.damageRadius = 0.3f;
            damageComponent.ownerPlayer = ownerPlayer;

            // Auto-destroy
            Destroy(miniZone, 1.5f);
        }

        private void CreateTrailDamageZone(Vector3 position)
        {
            // Create medium trail zone (radius 0.8 for visual, 0.4 for damage)
            Color zoneColor = PlasmaVisuals.GetChargeColor(chargeLevel);
            zoneColor.a = 0.4f;
            GameObject zone = PlasmaVisuals.CreatePulsingZone(position, 0.8f, zoneColor, 1.5f);
            zone.name = "PlasmaTrailZone";

            // Add damage component
            var damageComponent = zone.AddComponent<PlasmaTrailZoneDamage>();
            damageComponent.damagePerSecond = 30f;
            damageComponent.damageRadius = 0.4f;
            damageComponent.ownerPlayer = ownerPlayer;

            Destroy(zone, 1.5f);
        }

        private void CreateDamageField(Vector3 position)
        {
            // Create static damage field (completely static, no pulsing) with larger radius (8.0 visual, 4.0 damage)
            Color fieldColor = PlasmaVisuals.GetChargeColor(7); // Use max level color
            fieldColor.a = 0.5f;
            GameObject field = PlasmaVisuals.CreateStaticDamageField(position, 8.0f, fieldColor, 5f);
            field.name = "PlasmaDamageField";

            // Add damage component
            var damageComponent = field.AddComponent<PlasmaDamageFieldComponent>();
            damageComponent.damagePerSecond = 50f;
            damageComponent.ownerPlayer = ownerPlayer;
            damageComponent.damageRadius = 4f;

            Destroy(field, 5f);
        }
    }

    /// <summary>
    /// Trail damage zone component - optimized with base class
    /// </summary>
    public class PlasmaTrailZoneDamage : PlasmaDamageZoneBase
    {
        void Start()
        {
            damageInterval = 0.5f;
        }
    }

    /// <summary>
    /// Damage field component for level 7 - optimized with base class
    /// </summary>
    public class PlasmaDamageFieldComponent : PlasmaDamageZoneBase
    {
        void Start()
        {
            damageInterval = 0.3f;
        }
    }
}
