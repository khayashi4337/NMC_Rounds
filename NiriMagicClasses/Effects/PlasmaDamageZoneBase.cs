using UnityEngine;
using System.Collections.Generic;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Base class for plasma damage zones
    /// Optimized damage detection without physical colliders
    /// </summary>
    public abstract class PlasmaDamageZoneBase : MonoBehaviour
    {
        public float damagePerSecond = 30f;
        public float damageRadius = 0.4f;
        public Player ownerPlayer;

        protected Dictionary<int, float> lastDamageTimes = new Dictionary<int, float>();
        protected float damageInterval = 0.5f;

        private float nextDamageCheck = 0f;
        private const float checkFrequency = 0.1f; // Check every 0.1s instead of every FixedUpdate

        void FixedUpdate()
        {
            // Optimize: Don't check damage every physics frame
            if (Time.time < nextDamageCheck) return;
            nextDamageCheck = Time.time + checkFrequency;

            CheckAndApplyDamage();
        }

        protected virtual void CheckAndApplyDamage()
        {
            // Use Physics2D.OverlapCircleAll to detect targets without collider
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, damageRadius);

            foreach (var collision in colliders)
            {
                // Ignore projectiles (including main bullet)
                if (collision.GetComponent<ProjectileHit>() != null) continue;

                var healthHandler = collision.GetComponent<HealthHandler>();
                if (healthHandler != null)
                {
                    int instanceID = collision.gameObject.GetInstanceID();

                    if (!lastDamageTimes.ContainsKey(instanceID) || Time.time - lastDamageTimes[instanceID] >= damageInterval)
                    {
                        // Damage everyone including owner
                        healthHandler.TakeDamage(new Vector2(0, 0), transform.position, null, ownerPlayer);
                        lastDamageTimes[instanceID] = Time.time;
                    }
                }
            }
        }

        void OnDestroy()
        {
            // Clean up dictionary to prevent memory leaks
            if (lastDamageTimes != null)
            {
                lastDamageTimes.Clear();
                lastDamageTimes = null;
            }
        }

        // Optional: Draw gizmos for debugging
        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.2f, 0.5f, 1f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, damageRadius);
        }
    }
}
