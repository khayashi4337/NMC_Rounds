using UnityEngine;
using System.Collections.Generic;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Attack effects for Symphony note patterns (2xx)
    /// </summary>
    public static class SymphonyAttackEffects
    {
        /// <summary>
        /// 211: Sonic Beam - Forward beam attack
        /// </summary>
        public static void SonicBeam(Player player)
        {
            Vector3 aimDirection = GetAimDirection(player);

            GameObject beam = new GameObject("SonicBeam");
            beam.transform.position = player.transform.position;
            beam.transform.right = aimDirection;

            var beamComponent = beam.AddComponent<SonicBeamProjectile>();
            beamComponent.Initialize(player, aimDirection, player.data.weaponHandler.gun.damage * 0.8f);
        }

        /// <summary>
        /// 212: Sonic Burst - AOE explosion around player
        /// </summary>
        public static void SonicBurst(Player player)
        {
            GameObject burst = new GameObject("SonicBurst");
            burst.transform.position = player.transform.position;

            var burstComponent = burst.AddComponent<SonicBurstEffect>();
            burstComponent.Initialize(player, player.data.weaponHandler.gun.damage * 1.2f, 4f);
        }

        /// <summary>
        /// 213: Targeted Notes - 3 homing notes to nearest enemy
        /// </summary>
        public static void TargetedNotes(Player player)
        {
            Player targetEnemy = FindNearestEnemy(player);
            if (targetEnemy == null) return;

            for (int i = 0; i < 3; i++)
            {
                GameObject note = CreateNoteProjectile(player, targetEnemy.transform.position, 0.3f * i);
                var noteComponent = note.AddComponent<HomingNoteProjectile>();
                noteComponent.Initialize(player, targetEnemy, player.data.weaponHandler.gun.damage * 0.5f, 8f);
            }
        }

        /// <summary>
        /// 221: Homing Notes - 5 fast homing notes
        /// </summary>
        public static void HomingNotes(Player player)
        {
            Player targetEnemy = FindNearestEnemy(player);
            if (targetEnemy == null) return;

            for (int i = 0; i < 5; i++)
            {
                GameObject note = CreateNoteProjectile(player, GetAimDirection(player), 0.15f * i);
                var noteComponent = note.AddComponent<HomingNoteProjectile>();
                noteComponent.Initialize(player, targetEnemy, player.data.weaponHandler.gun.damage * 0.4f, 12f);
            }
        }

        /// <summary>
        /// 222: Damage Field - Creates damaging area for 7 seconds
        /// </summary>
        public static void DamageField(Player player)
        {
            GameObject field = new GameObject("DamageField");
            field.transform.position = player.transform.position;

            var fieldComponent = field.AddComponent<DamageFieldEffect>();
            fieldComponent.Initialize(player, 7f, player.data.weaponHandler.gun.damage * 0.3f, 5f);
        }

        /// <summary>
        /// 223: Explosive Note - Single powerful explosive projectile
        /// </summary>
        public static void ExplosiveNote(Player player)
        {
            Vector3 aimDirection = GetAimDirection(player);

            GameObject note = CreateNoteProjectile(player, aimDirection, 0f);
            var noteComponent = note.AddComponent<ExplosiveNoteProjectile>();
            noteComponent.Initialize(player, aimDirection, player.data.weaponHandler.gun.damage * 2f, 10f, 3f);
        }

        /// <summary>
        /// 231: Random Notes - 10 notes in random directions
        /// </summary>
        public static void RandomNotes(Player player)
        {
            for (int i = 0; i < 10; i++)
            {
                float angle = Random.Range(0f, 360f);
                Vector3 direction = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad), 0f);

                GameObject note = CreateNoteProjectile(player, direction, 0.05f * i);
                var noteComponent = note.AddComponent<SimpleNoteProjectile>();
                noteComponent.Initialize(player, direction, player.data.weaponHandler.gun.damage * 0.35f, 15f);
            }
        }

        /// <summary>
        /// 232: Circle Notes - 8 notes in a circle
        /// </summary>
        public static void CircleNotes(Player player)
        {
            for (int i = 0; i < 8; i++)
            {
                float angle = (360f / 8f) * i;
                Vector3 direction = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad), 0f);

                GameObject note = CreateNoteProjectile(player, direction, 0f);
                var noteComponent = note.AddComponent<SimpleNoteProjectile>();
                noteComponent.Initialize(player, direction, player.data.weaponHandler.gun.damage * 0.6f, 12f);
            }
        }

        /// <summary>
        /// 233: Giant Note - Single massive slow projectile
        /// </summary>
        public static void GiantNote(Player player)
        {
            Vector3 aimDirection = GetAimDirection(player);

            GameObject note = CreateNoteProjectile(player, aimDirection, 0f);
            note.transform.localScale = Vector3.one * 3f; // 3x size

            var noteComponent = note.AddComponent<SimpleNoteProjectile>();
            noteComponent.Initialize(player, aimDirection, player.data.weaponHandler.gun.damage * 3f, 6f);
        }

        // Helper methods
        private static Vector3 GetAimDirection(Player player)
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = 0f;
            Vector3 direction = (mousePosition - player.transform.position).normalized;
            return direction;
        }

        private static Player FindNearestEnemy(Player player)
        {
            Player[] allPlayers = Object.FindObjectsOfType<Player>();
            Player nearest = null;
            float minDistance = float.MaxValue;

            foreach (Player other in allPlayers)
            {
                if (other.playerID == player.playerID) continue;

                float distance = Vector3.Distance(player.transform.position, other.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = other;
                }
            }

            return nearest;
        }

        private static GameObject CreateNoteProjectile(Player player, Vector3 direction, float delay)
        {
            GameObject note = new GameObject("MusicNote");
            note.transform.position = player.transform.position;

            // Normalize direction if it's a Vector3
            if (direction.magnitude > 0)
            {
                note.transform.right = direction.normalized;
            }

            // Add visual
            var sprite = note.AddComponent<SpriteRenderer>();
            sprite.sprite = CreateNoteSprite();
            sprite.color = new Color(0.5f, 0.8f, 1f, 0.9f); // Cyan
            sprite.sortingOrder = 100;
            note.transform.localScale = Vector3.one * 0.5f;

            // Add collider
            var collider = note.AddComponent<CircleCollider2D>();
            collider.radius = 0.5f;
            collider.isTrigger = true;

            // Add rigidbody
            var rb = note.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.isKinematic = false;

            return note;
        }

        private static Sprite CreateNoteSprite()
        {
            int size = 32;
            Texture2D texture = new Texture2D(size, size);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - size / 2f;
                    float dy = y - size / 2f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);

                    if (distance < size / 2f)
                    {
                        texture.SetPixel(x, y, Color.white);
                    }
                    else
                    {
                        texture.SetPixel(x, y, new Color(1, 1, 1, 0));
                    }
                }
            }
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32);
        }
    }

    // Projectile components
    public class SimpleNoteProjectile : MonoBehaviour
    {
        private Player owner;
        private Vector3 direction;
        private float damage;
        private float speed;
        private float lifetime = 5f;
        private float spawnTime;
        private HashSet<int> hitPlayers = new HashSet<int>();

        public void Initialize(Player p, Vector3 dir, float dmg, float spd)
        {
            owner = p;
            direction = dir.normalized;
            damage = dmg;
            speed = spd;
            spawnTime = Time.time;
        }

        void Update()
        {
            transform.position += direction * speed * Time.deltaTime;

            if (Time.time - spawnTime > lifetime)
            {
                Destroy(gameObject);
            }
        }

        void OnTriggerEnter2D(Collider2D collision)
        {
            var player = collision.GetComponent<Player>();
            if (player != null && player.playerID != owner.playerID && !hitPlayers.Contains(player.playerID))
            {
                hitPlayers.Add(player.playerID);
                var health = player.data.healthHandler;
                if (health != null)
                {
                    Vector2 damageDir = direction * damage;
                    health.TakeDamage(damageDir, transform.position, null, owner, true);
                }
                Destroy(gameObject);
            }
        }
    }

    public class HomingNoteProjectile : MonoBehaviour
    {
        private Player owner;
        private Player target;
        private float damage;
        private float speed;
        private float lifetime = 8f;
        private float spawnTime;
        private float homingStrength = 5f;
        private Vector3 velocity;

        public void Initialize(Player p, Player t, float dmg, float spd)
        {
            owner = p;
            target = t;
            damage = dmg;
            speed = spd;
            spawnTime = Time.time;
            velocity = (target.transform.position - transform.position).normalized * speed;
        }

        void Update()
        {
            if (target != null)
            {
                Vector3 targetDir = (target.transform.position - transform.position).normalized;
                velocity = Vector3.Lerp(velocity, targetDir * speed, homingStrength * Time.deltaTime);
            }

            transform.position += velocity * Time.deltaTime;

            if (Time.time - spawnTime > lifetime)
            {
                Destroy(gameObject);
            }
        }

        void OnTriggerEnter2D(Collider2D collision)
        {
            var player = collision.GetComponent<Player>();
            if (player != null && player.playerID != owner.playerID)
            {
                var health = player.data.healthHandler;
                if (health != null)
                {
                    Vector2 damageDir = velocity.normalized * damage;
                    health.TakeDamage(damageDir, transform.position, null, owner, true);
                }
                Destroy(gameObject);
            }
        }
    }

    public class ExplosiveNoteProjectile : MonoBehaviour
    {
        private Player owner;
        private Vector3 direction;
        private float damage;
        private float speed;
        private float explosionRadius;
        private float lifetime = 5f;
        private float spawnTime;

        public void Initialize(Player p, Vector3 dir, float dmg, float spd, float expRadius)
        {
            owner = p;
            direction = dir.normalized;
            damage = dmg;
            speed = spd;
            explosionRadius = expRadius;
            spawnTime = Time.time;
        }

        void Update()
        {
            transform.position += direction * speed * Time.deltaTime;

            if (Time.time - spawnTime > lifetime)
            {
                Explode();
            }
        }

        void OnTriggerEnter2D(Collider2D collision)
        {
            var player = collision.GetComponent<Player>();
            if (player != null && player.playerID != owner.playerID)
            {
                Explode();
            }
        }

        void Explode()
        {
            Player[] allPlayers = FindObjectsOfType<Player>();
            foreach (Player player in allPlayers)
            {
                if (player.playerID == owner.playerID) continue;

                float distance = Vector3.Distance(transform.position, player.transform.position);
                if (distance <= explosionRadius)
                {
                    float damageMultiplier = 1f - (distance / explosionRadius);
                    var health = player.data.healthHandler;
                    if (health != null)
                    {
                        Vector2 damageDir = (player.transform.position - transform.position).normalized * damage * damageMultiplier;
                        health.TakeDamage(damageDir, transform.position, null, owner, true);
                    }
                }
            }

            // Visual effect
            CreateExplosionVisual();
            Destroy(gameObject);
        }

        void CreateExplosionVisual()
        {
            GameObject explosion = new GameObject("Explosion");
            explosion.transform.position = transform.position;

            var sprite = explosion.AddComponent<SpriteRenderer>();
            sprite.color = new Color(1f, 0.5f, 0f, 0.7f);
            sprite.sortingOrder = 99;
            explosion.transform.localScale = Vector3.one * explosionRadius * 2f;

            Destroy(explosion, 0.5f);
        }
    }

    public class SonicBeamProjectile : MonoBehaviour
    {
        private Player owner;
        private Vector3 direction;
        private float damage;
        private float speed = 20f;
        private float lifetime = 3f;
        private float spawnTime;
        private float beamWidth = 1.5f;
        private HashSet<int> hitPlayers = new HashSet<int>();

        public void Initialize(Player p, Vector3 dir, float dmg)
        {
            owner = p;
            direction = dir.normalized;
            damage = dmg;
            spawnTime = Time.time;

            CreateBeamVisual();
        }

        void Update()
        {
            transform.position += direction * speed * Time.deltaTime;
            CheckHits();

            if (Time.time - spawnTime > lifetime)
            {
                Destroy(gameObject);
            }
        }

        void CheckHits()
        {
            Player[] allPlayers = FindObjectsOfType<Player>();
            foreach (Player player in allPlayers)
            {
                if (player.playerID == owner.playerID) continue;
                if (hitPlayers.Contains(player.playerID)) continue;

                float distance = Vector3.Distance(transform.position, player.transform.position);
                if (distance <= beamWidth)
                {
                    hitPlayers.Add(player.playerID);
                    var health = player.data.healthHandler;
                    if (health != null)
                    {
                        Vector2 damageDir = direction * damage;
                        health.TakeDamage(damageDir, player.transform.position, null, owner, true);
                    }
                }
            }
        }

        void CreateBeamVisual()
        {
            var sprite = gameObject.AddComponent<SpriteRenderer>();
            sprite.sprite = CreateSimpleSprite();
            sprite.color = new Color(0.5f, 0.8f, 1f, 0.8f);
            sprite.sortingOrder = 100;
            transform.localScale = new Vector3(2f, beamWidth, 1f);
        }

        private Sprite CreateSimpleSprite()
        {
            Texture2D texture = new Texture2D(32, 32);
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    texture.SetPixel(x, y, Color.white);
                }
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32);
        }
    }

    public class SonicBurstEffect : MonoBehaviour
    {
        private Player owner;
        private float damage;
        private float radius;
        private float expansionSpeed = 10f;
        private float currentRadius = 0f;
        private HashSet<int> hitPlayers = new HashSet<int>();

        public void Initialize(Player p, float dmg, float rad)
        {
            owner = p;
            damage = dmg;
            radius = rad;

            CreateVisual();
        }

        void Update()
        {
            currentRadius += expansionSpeed * Time.deltaTime;
            transform.localScale = Vector3.one * currentRadius * 2f;

            CheckHits();

            if (currentRadius >= radius)
            {
                Destroy(gameObject);
            }
        }

        void CheckHits()
        {
            Player[] allPlayers = FindObjectsOfType<Player>();
            foreach (Player player in allPlayers)
            {
                if (player.playerID == owner.playerID) continue;
                if (hitPlayers.Contains(player.playerID)) continue;

                float distance = Vector3.Distance(transform.position, player.transform.position);
                if (distance <= currentRadius && distance >= currentRadius - 0.5f)
                {
                    hitPlayers.Add(player.playerID);
                    var health = player.data.healthHandler;
                    if (health != null)
                    {
                        Vector2 damageDir = (player.transform.position - transform.position).normalized * damage;
                        health.TakeDamage(damageDir, player.transform.position, null, owner, true);
                    }
                }
            }
        }

        void CreateVisual()
        {
            var sprite = gameObject.AddComponent<SpriteRenderer>();
            sprite.sprite = CreateCircleSprite();
            sprite.color = new Color(0.5f, 0.8f, 1f, 0.5f);
            sprite.sortingOrder = 95;
        }

        private Sprite CreateCircleSprite()
        {
            int size = 64;
            Texture2D texture = new Texture2D(size, size);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - size / 2f;
                    float dy = y - size / 2f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    if (distance < size / 2f)
                    {
                        texture.SetPixel(x, y, Color.white);
                    }
                    else
                    {
                        texture.SetPixel(x, y, new Color(1, 1, 1, 0));
                    }
                }
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32);
        }
    }

    public class DamageFieldEffect : MonoBehaviour
    {
        private Player owner;
        private float duration;
        private float damagePerTick;
        private float radius;
        private float endTime;
        private float tickInterval = 0.5f;
        private float lastTickTime;

        public void Initialize(Player p, float dur, float dmgPerTick, float rad)
        {
            owner = p;
            duration = dur;
            damagePerTick = dmgPerTick;
            radius = rad;
            endTime = Time.time + duration;
            lastTickTime = Time.time;

            CreateVisual();
        }

        void Update()
        {
            if (Time.time >= endTime)
            {
                Destroy(gameObject);
                return;
            }

            if (Time.time - lastTickTime >= tickInterval)
            {
                DamageEnemies();
                lastTickTime = Time.time;
            }
        }

        void DamageEnemies()
        {
            Player[] allPlayers = FindObjectsOfType<Player>();
            foreach (Player player in allPlayers)
            {
                if (player.playerID == owner.playerID) continue;

                float distance = Vector3.Distance(transform.position, player.transform.position);
                if (distance <= radius)
                {
                    var health = player.data.healthHandler;
                    if (health != null)
                    {
                        Vector2 damage = Vector2.zero;
                        health.TakeDamage(damage, player.transform.position, null, owner, true);
                    }
                }
            }
        }

        void CreateVisual()
        {
            var sprite = gameObject.AddComponent<SpriteRenderer>();
            sprite.sprite = CreateCircleSprite();
            sprite.color = new Color(0.5f, 0.8f, 1f, 0.3f);
            sprite.sortingOrder = 90;
            transform.localScale = Vector3.one * radius * 2f;
        }

        private Sprite CreateCircleSprite()
        {
            int size = 64;
            Texture2D texture = new Texture2D(size, size);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - size / 2f;
                    float dy = y - size / 2f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    if (distance < size / 2f)
                    {
                        texture.SetPixel(x, y, Color.white);
                    }
                    else
                    {
                        texture.SetPixel(x, y, new Color(1, 1, 1, 0));
                    }
                }
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32);
        }
    }
}
