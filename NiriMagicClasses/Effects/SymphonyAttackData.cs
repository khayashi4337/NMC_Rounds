using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Symphony attack data - creates sound wave ripples on bullet impact
    /// </summary>
    public class SymphonyAttackData : MonoBehaviour
    {
        public int waveCount = 1; // Number of sound wave ripples
        public float waveDamagePercent = 0.5f; // Damage as percent of bullet damage
        public float waveRadius = 3f; // Max radius of sound wave
        public float waveSpeed = 8f; // Speed at which waves expand
        public float waveDuration = 0.5f; // How long each wave lasts

        private Player ownerPlayer;
        private Gun gun;
        private bool isHooked = false;

        void Start()
        {
            ownerPlayer = GetComponent<Player>();
            if (ownerPlayer == null)
            {
                Destroy(this);
                return;
            }

            gun = ownerPlayer.data.weaponHandler.gun;
            HookGun();
        }

        void OnEnable()
        {
            HookGun();
        }

        private void HookGun()
        {
            if (isHooked) return;
            if (gun == null && ownerPlayer != null)
            {
                gun = ownerPlayer.data.weaponHandler.gun;
            }

            if (gun != null)
            {
                gun.ShootPojectileAction += OnShootProjectile;
                isHooked = true;
            }
        }

        void OnDisable()
        {
            if (gun != null && isHooked)
            {
                gun.ShootPojectileAction -= OnShootProjectile;
                isHooked = false;
            }
        }

        private void OnShootProjectile(GameObject projectile)
        {
            // Hook projectile hit event
            var projectileBehavior = projectile.GetComponent<ProjectileHit>();
            if (projectileBehavior != null)
            {
                var symphonyBullet = projectile.AddComponent<SymphonyBullet>();
                symphonyBullet.Initialize(this, gun.damage, ownerPlayer.playerID);
            }
        }

        void OnDestroy()
        {
            if (gun != null && isHooked)
            {
                gun.ShootPojectileAction -= OnShootProjectile;
                isHooked = false;
            }
        }
    }

    /// <summary>
    /// Component attached to Symphony bullets to create sound waves on impact
    /// </summary>
    public class SymphonyBullet : MonoBehaviour
    {
        private SymphonyAttackData symphonyData;
        private float bulletDamage;
        private int ownerPlayerId;
        private bool hasTriggered = false;

        public void Initialize(SymphonyAttackData data, float damage, int ownerId)
        {
            symphonyData = data;
            bulletDamage = damage;
            ownerPlayerId = ownerId;
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (hasTriggered) return;
            hasTriggered = true;

            CreateSoundWaves();
        }

        private void CreateSoundWaves()
        {
            if (symphonyData == null) return;

            Vector3 impactPosition = transform.position;

            // Create multiple sound wave ripples based on waveCount
            for (int i = 0; i < symphonyData.waveCount; i++)
            {
                float delay = i * 0.1f; // Stagger wave creation
                StartCoroutine(CreateSoundWaveDelayed(impactPosition, delay));
            }
        }

        private IEnumerator CreateSoundWaveDelayed(Vector3 position, float delay)
        {
            yield return new WaitForSeconds(delay);

            GameObject wave = new GameObject("SoundWave");
            wave.transform.position = position;

            var waveComponent = wave.AddComponent<SoundWave>();
            waveComponent.Initialize(
                symphonyData.waveRadius,
                symphonyData.waveSpeed,
                symphonyData.waveDuration,
                bulletDamage * symphonyData.waveDamagePercent,
                ownerPlayerId
            );
        }
    }

    /// <summary>
    /// Individual sound wave ripple that expands and damages enemies
    /// </summary>
    public class SoundWave : MonoBehaviour
    {
        private float maxRadius;
        private float expansionSpeed;
        private float duration;
        private float damage;
        private int ownerPlayerId;

        private float currentRadius = 0f;
        private float elapsedTime = 0f;
        private HashSet<int> damagedPlayers = new HashSet<int>();

        private SpriteRenderer spriteRenderer;
        private GameObject visual;

        public void Initialize(float radius, float speed, float dur, float dmg, int ownerId)
        {
            maxRadius = radius;
            expansionSpeed = speed;
            duration = dur;
            damage = dmg;
            ownerPlayerId = ownerId;

            CreateVisual();
        }

        private void CreateVisual()
        {
            visual = new GameObject("WaveVisual");
            visual.transform.SetParent(transform);
            visual.transform.localPosition = Vector3.zero;

            spriteRenderer = visual.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = CreateRingSprite();
            spriteRenderer.color = new Color(0.5f, 0.8f, 1f, 0.6f); // Cyan
            spriteRenderer.sortingOrder = 95;
        }

        private Sprite CreateRingSprite()
        {
            int size = 128;
            Texture2D texture = new Texture2D(size, size);
            Color transparent = new Color(1, 1, 1, 0);
            Color ringColor = new Color(0.5f, 0.8f, 1f, 1f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - size / 2f;
                    float dy = y - size / 2f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float normalizedDist = distance / (size / 2f);

                    // Create ring shape (donut)
                    if (normalizedDist > 0.85f && normalizedDist < 1.0f)
                    {
                        float alpha = 1f - (normalizedDist - 0.85f) / 0.15f;
                        texture.SetPixel(x, y, new Color(ringColor.r, ringColor.g, ringColor.b, alpha));
                    }
                    else
                    {
                        texture.SetPixel(x, y, transparent);
                    }
                }
            }
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32);
        }

        void Update()
        {
            elapsedTime += Time.deltaTime;

            // Expand the wave
            currentRadius = Mathf.Min(currentRadius + expansionSpeed * Time.deltaTime, maxRadius);

            // Update visual scale
            float scale = currentRadius * 2f;
            visual.transform.localScale = Vector3.one * scale;

            // Fade out over time
            float alpha = 1f - (elapsedTime / duration);
            var color = spriteRenderer.color;
            spriteRenderer.color = new Color(color.r, color.g, color.b, alpha * 0.6f);

            // Check for enemies in range
            CheckForEnemies();

            // Destroy when duration expires
            if (elapsedTime >= duration)
            {
                Destroy(gameObject);
            }
        }

        private void CheckForEnemies()
        {
            Player[] allPlayers = FindObjectsOfType<Player>();

            foreach (Player player in allPlayers)
            {
                if (player.playerID == ownerPlayerId) continue;
                if (damagedPlayers.Contains(player.playerID)) continue;

                float distance = Vector3.Distance(transform.position, player.transform.position);

                // Check if player is within the wave ring (current radius ± tolerance)
                float tolerance = 0.5f;
                if (Mathf.Abs(distance - currentRadius) <= tolerance)
                {
                    DamagePlayer(player);
                    damagedPlayers.Add(player.playerID);
                }
            }
        }

        private void DamagePlayer(Player target)
        {
            if (target == null) return;

            var healthHandler = target.GetComponent<HealthHandler>();
            if (healthHandler != null)
            {
                // Get owner player for damage attribution
                Player ownerPlayerObj = null;
                Player[] allPlayers = FindObjectsOfType<Player>();
                foreach (Player p in allPlayers)
                {
                    if (p.playerID == ownerPlayerId)
                    {
                        ownerPlayerObj = p;
                        break;
                    }
                }

                Vector2 damageDirection = (target.transform.position - transform.position).normalized;
                healthHandler.TakeDamage(damageDirection * damage, target.transform.position, null, ownerPlayerObj);
                Debug.Log($"[Symphony] Sound wave dealt {damage} damage to Player {target.playerID}");
            }
        }

        void OnDrawGizmos()
        {
            // Visualize sound wave radius in editor
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, currentRadius);
        }
    }
}
