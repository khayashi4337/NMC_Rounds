using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// System that summons a dark shark on block usage
    /// The shark moves slowly and applies all Deep Ocean debuffs on contact
    /// </summary>
    public class DarkSharkSystem : MonoBehaviour
    {
        private Player ownerPlayer;
        private Block block;

        private float sharkSpeed = 3f; // Slow movement speed
        private float speedMultiplier = 1f; // Speed multiplier (can be increased by cards)
        private float sharkLifetime = 20f; // How long shark exists (increased from 8f to 20f)
        private float sharkSize = 3.75f; // Shark visual size (increased from 2.5f to 3.75f, 1.5x)

        // Swarm parameters
        private bool swarmEnabled = false;
        private int swarmCount = 0;

        // Cooldown to prevent spam
        private float cooldownTime = 2f; // Cooldown between summons
        private float lastSummonTime = -999f; // Last summon time

        /// <summary>
        /// Increase shark speed by a multiplier
        /// </summary>
        public void IncreaseSpeed(float multiplier)
        {
            speedMultiplier *= multiplier;
        }

        /// <summary>
        /// Enable swarm of small sharks
        /// </summary>
        public void EnableSwarm(int count)
        {
            swarmEnabled = true;
            swarmCount = count;
        }

        void Start()
        {
            ownerPlayer = GetComponent<Player>();
            if (ownerPlayer == null)
            {
                Destroy(this);
                return;
            }

            block = ownerPlayer.data.block;
            if (block != null)
            {
                block.BlockAction += OnBlockTriggered;
            }
        }

        private void OnBlockTriggered(BlockTrigger.BlockTriggerType trigger)
        {
            // Check cooldown
            if (Time.time - lastSummonTime < cooldownTime)
            {
                return; // Still on cooldown
            }

            // Summon dark shark
            SummonDarkShark();
            lastSummonTime = Time.time;
        }

        private void SummonDarkShark()
        {
            if (ownerPlayer == null) return;

            // Get aim direction (mouse position)
            Vector3 aimDirection = GetAimDirection();

            // Create shark projectile
            GameObject shark = new GameObject("DarkShark");
            shark.transform.position = ownerPlayer.transform.position;
            shark.transform.right = aimDirection;

            // Add visual component
            var spriteRenderer = shark.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = CreateSharkSprite();
            spriteRenderer.color = new Color(0.1f, 0.1f, 0.3f, 0.9f); // Dark blue-purple
            spriteRenderer.sortingOrder = 100;
            shark.transform.localScale = Vector3.one * sharkSize;

            // Add shark behavior
            var sharkBehavior = shark.AddComponent<DarkShark>();
            sharkBehavior.Initialize(aimDirection, sharkSpeed * speedMultiplier, sharkLifetime, ownerPlayer.playerID);

            // Add swarm if enabled
            if (swarmEnabled && swarmCount > 0)
            {
                sharkBehavior.EnableSwarm(swarmCount, sharkSpeed * speedMultiplier * 0.8f, sharkSize * 0.4f);
            }

            Debug.Log($"[DarkShark] Shark summoned by Player {ownerPlayer.playerID} (Speed: {sharkSpeed * speedMultiplier}, Swarm: {swarmEnabled})");
        }

        private Vector3 GetAimDirection()
        {
            if (ownerPlayer == null) return Vector3.right;

            // Get mouse position in world space
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = 0f;

            // Calculate direction from player to mouse cursor
            Vector3 playerPosition = ownerPlayer.transform.position;
            Vector3 direction = (mousePosition - playerPosition).normalized;

            return direction;
        }

        private Sprite CreateSharkSprite()
        {
            // Create a simple shark shape (triangle-like)
            Texture2D texture = new Texture2D(64, 32);
            Color transparent = new Color(1, 1, 1, 0);
            Color sharkColor = new Color(0.1f, 0.1f, 0.3f, 1f); // Dark blue

            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    // Create shark shape (elongated triangle)
                    float normalizedX = x / 64f;
                    float normalizedY = (y - 16f) / 16f; // Center Y

                    // Shark body shape
                    bool isInShark = false;

                    // Main body (elongated oval)
                    float bodyWidth = Mathf.Abs(normalizedY) * 0.8f;
                    if (normalizedX > 0.2f && normalizedX < 0.9f && bodyWidth < 0.5f)
                    {
                        isInShark = true;
                    }

                    // Head (pointed front)
                    if (normalizedX > 0.9f && Mathf.Abs(normalizedY) < (1f - normalizedX) * 2f)
                    {
                        isInShark = true;
                    }

                    // Tail fin
                    if (normalizedX < 0.2f && Mathf.Abs(normalizedY) < 0.6f)
                    {
                        isInShark = true;
                    }

                    if (isInShark)
                    {
                        texture.SetPixel(x, y, sharkColor);
                    }
                    else
                    {
                        texture.SetPixel(x, y, transparent);
                    }
                }
            }
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, 64, 32), new Vector2(0.5f, 0.5f), 32);
        }

        void OnDestroy()
        {
            // Unsubscribe from block events
            if (ownerPlayer != null && block != null)
            {
                block.BlockAction -= OnBlockTriggered;
            }
        }
    }

    /// <summary>
    /// Individual dark shark projectile behavior
    /// </summary>
    public class DarkShark : MonoBehaviour
    {
        private Vector3 direction;
        private float speed;
        private float lifetime;
        private int ownerPlayerId;
        private float spawnTime;

        private const float detectionRadius = 1.5f; // Detection radius for applying debuffs

        // Swarm parameters
        private List<GameObject> swarmSharks = new List<GameObject>();
        private int swarmCount = 0;
        private float swarmSpeed = 0f;
        private float swarmSize = 0f;

        public void Initialize(Vector3 dir, float spd, float life, int ownerId)
        {
            direction = dir.normalized;
            speed = spd;
            lifetime = life;
            ownerPlayerId = ownerId;
            spawnTime = Time.time;
        }

        /// <summary>
        /// Enable swarm of small sharks around this main shark
        /// </summary>
        public void EnableSwarm(int count, float swarmSpd, float swarmSz)
        {
            swarmCount = count;
            swarmSpeed = swarmSpd;
            swarmSize = swarmSz;

            // Create swarm sharks
            CreateSwarm();
        }

        private void CreateSwarm()
        {
            for (int i = 0; i < swarmCount; i++)
            {
                GameObject swarmShark = new GameObject($"SwarmShark_{i}");
                swarmShark.transform.position = transform.position;

                // Add visual component (smaller shark)
                var spriteRenderer = swarmShark.AddComponent<SpriteRenderer>();
                spriteRenderer.sprite = GetComponent<SpriteRenderer>().sprite;
                spriteRenderer.color = new Color(0.2f, 0.2f, 0.4f, 0.7f); // Slightly lighter and transparent
                spriteRenderer.sortingOrder = 99;
                swarmShark.transform.localScale = Vector3.one * swarmSize;

                // Add swarm behavior
                var swarmBehavior = swarmShark.AddComponent<SwarmShark>();
                swarmBehavior.Initialize(this.transform, i, swarmCount, swarmSpeed);

                swarmSharks.Add(swarmShark);
            }
        }

        void Update()
        {
            // Move shark
            transform.position += direction * speed * Time.deltaTime;

            // Check lifetime
            if (Time.time - spawnTime > lifetime)
            {
                Destroy(gameObject);
                return;
            }

            // Check for enemy players in range
            CheckForEnemies();
        }

        private void CheckForEnemies()
        {
            // Find all players
            Player[] allPlayers = FindObjectsOfType<Player>();

            foreach (Player player in allPlayers)
            {
                if (player.playerID == ownerPlayerId) continue; // Skip owner

                // Check distance
                float distance = Vector3.Distance(transform.position, player.transform.position);
                if (distance <= detectionRadius)
                {
                    // Apply all Deep Ocean debuffs
                    ApplyAllDebuffs(player);
                }
            }
        }

        private void ApplyAllDebuffs(Player target)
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

            // Apply Normal bubble effect (wet - movement speed reduction)
            var wetEffect = target.GetComponent<WetEffect>();
            if (wetEffect == null)
            {
                wetEffect = target.gameObject.AddComponent<WetEffect>();
            }
            wetEffect.Initialize(target, 3f);

            // Apply Freeze debuff (separate from FreezeEffect)
            var freezeEffectComponent = target.GetComponent<FreezeEffect>();
            if (freezeEffectComponent == null)
            {
                freezeEffectComponent = target.gameObject.AddComponent<FreezeEffect>();
            }
            freezeEffectComponent.Initialize(target, 2f);

            // Apply bubble effects (Salt, Darkness, Erosion)
            var bubbleEffect = target.GetComponent<BubbleEffect>();
            if (bubbleEffect == null)
            {
                bubbleEffect = target.gameObject.AddComponent<BubbleEffect>();
            }

            // Apply Salt bubble effect (damage over time)
            if (ownerPlayerObj != null)
            {
                bubbleEffect.ApplySalt(4f, 5f, ownerPlayerObj); // 4s, 5 damage/sec
            }

            // Apply Darkness bubble effect (vision reduction)
            bubbleEffect.ApplyDarkness(5f); // 5s duration

            // Apply Erosion bubble effect (strong DoT)
            if (ownerPlayerObj != null)
            {
                bubbleEffect.ApplyErosion(4f, 10f, ownerPlayerObj); // 4s, 10 damage/sec
            }

            Debug.Log($"[DarkShark] Applied all debuffs to Player {target.playerID}");
        }

        void OnDrawGizmos()
        {
            // Visualize detection radius in editor
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
        }

        void OnDestroy()
        {
            // Destroy all swarm sharks when main shark is destroyed
            foreach (var swarmShark in swarmSharks)
            {
                if (swarmShark != null)
                {
                    Destroy(swarmShark);
                }
            }
            swarmSharks.Clear();
        }
    }

    /// <summary>
    /// Small shark that follows the main shark in a swarm pattern
    /// </summary>
    public class SwarmShark : MonoBehaviour
    {
        private Transform mainShark;
        private int index;
        private float speed;

        // Elliptical offset parameters (shark is rectangular, so use ellipse)
        private float radiusX; // Horizontal radius (along shark's length)
        private float radiusY; // Vertical radius (perpendicular to shark)
        private float fixedAngle; // Fixed angle for this swarm shark (no rotation)
        private Vector3 localOffset; // Fixed offset from main shark

        public void Initialize(Transform main, int idx, int total, float spd)
        {
            mainShark = main;
            index = idx;
            speed = spd;

            // Random angle (0-360 degrees)
            fixedAngle = UnityEngine.Random.Range(0f, 360f);

            // Random radius in range
            float minRadius = 1.5f;
            float maxRadius = 3.5f;
            float randomRadius = UnityEngine.Random.Range(minRadius, maxRadius);

            // Elliptical parameters (elongated along shark's direction)
            radiusX = randomRadius * 1.8f; // Longer horizontally (behind/beside shark)
            radiusY = randomRadius * 0.8f; // Shorter vertically

            // Calculate fixed local offset (elliptical)
            float radians = fixedAngle * Mathf.Deg2Rad;
            float offsetX = Mathf.Cos(radians) * radiusX;
            float offsetY = Mathf.Sin(radians) * radiusY;

            // Bias offset to be more behind the shark (negative X in local space)
            offsetX -= radiusX * 0.3f; // Shift center backwards

            localOffset = new Vector3(offsetX, offsetY, 0f);
        }

        void Update()
        {
            if (mainShark == null)
            {
                Destroy(gameObject);
                return;
            }

            // Calculate world position based on main shark's rotation
            Vector3 rotatedOffset = mainShark.TransformDirection(localOffset);
            Vector3 targetPos = mainShark.position + rotatedOffset;

            // Move towards target position (smooth follow)
            transform.position = Vector3.Lerp(transform.position, targetPos, speed * Time.deltaTime * 0.8f);

            // Rotate to match main shark's direction (with some variation)
            float angleVariation = Mathf.Sin(Time.time * 1.5f + index) * 15f; // ±15 degrees variation
            Quaternion targetRotation = mainShark.rotation * Quaternion.Euler(0f, 0f, angleVariation);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }
    }
}
