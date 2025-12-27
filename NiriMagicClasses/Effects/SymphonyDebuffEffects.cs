using UnityEngine;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Debuff effects for Symphony note patterns (3xx)
    /// </summary>
    public static class SymphonyDebuffEffects
    {
        /// <summary>
        /// 311: Slow enemies movement speed -40% for 5s
        /// </summary>
        public static void SlowEnemies(Player player)
        {
            ApplyDebuffToAllEnemies(player, (enemy) =>
            {
                var slow = enemy.gameObject.GetComponent<SymphonySlowEffect>();
                if (slow == null)
                {
                    slow = enemy.gameObject.AddComponent<SymphonySlowEffect>();
                }
                slow.Initialize(enemy, 5f, 0.6f); // 0.6 = 40% reduction
            });
        }

        /// <summary>
        /// 312: Weaken enemies damage -30% for 7s
        /// </summary>
        public static void WeakenEnemies(Player player)
        {
            ApplyDebuffToAllEnemies(player, (enemy) =>
            {
                var weaken = enemy.gameObject.GetComponent<SymphonyWeakenEffect>();
                if (weaken == null)
                {
                    weaken = enemy.gameObject.AddComponent<SymphonyWeakenEffect>();
                }
                weaken.Initialize(enemy, 7f, 0.7f); // 0.7 = 30% reduction
            });
        }

        /// <summary>
        /// 313: Reduce enemy jump power -50% for 5s
        /// </summary>
        public static void ReduceJump(Player player)
        {
            ApplyDebuffToAllEnemies(player, (enemy) =>
            {
                var jumpDebuff = enemy.gameObject.GetComponent<SymphonyJumpDebuffEffect>();
                if (jumpDebuff == null)
                {
                    jumpDebuff = enemy.gameObject.AddComponent<SymphonyJumpDebuffEffect>();
                }
                jumpDebuff.Initialize(enemy, 5f, 0.5f); // 0.5 = 50% reduction
            });
        }

        /// <summary>
        /// 321: Slow enemy reload -40% for 7s
        /// </summary>
        public static void SlowReload(Player player)
        {
            ApplyDebuffToAllEnemies(player, (enemy) =>
            {
                var reloadDebuff = enemy.gameObject.GetComponent<SymphonyReloadDebuffEffect>();
                if (reloadDebuff == null)
                {
                    reloadDebuff = enemy.gameObject.AddComponent<SymphonyReloadDebuffEffect>();
                }
                reloadDebuff.Initialize(enemy, 7f, 1.4f); // 1.4 = 40% slower
            });
        }

        /// <summary>
        /// 322: Poison enemies 5 damage/s for 7s
        /// </summary>
        public static void PoisonEnemies(Player player)
        {
            ApplyDebuffToAllEnemies(player, (enemy) =>
            {
                var poison = enemy.gameObject.GetComponent<SymphonyPoisonEffect>();
                if (poison == null)
                {
                    poison = enemy.gameObject.AddComponent<SymphonyPoisonEffect>();
                }
                poison.Initialize(enemy, 7f, 5f, player);
            });
        }

        /// <summary>
        /// 323: Reduce enemy vision for 5s
        /// </summary>
        public static void ReduceVision(Player player)
        {
            ApplyDebuffToAllEnemies(player, (enemy) =>
            {
                var visionDebuff = enemy.gameObject.GetComponent<SymphonyVisionDebuffEffect>();
                if (visionDebuff == null)
                {
                    visionDebuff = enemy.gameObject.AddComponent<SymphonyVisionDebuffEffect>();
                }
                visionDebuff.Initialize(enemy, 5f);
            });
        }

        /// <summary>
        /// 331: Stun enemies for 2s
        /// </summary>
        public static void StunEnemies(Player player)
        {
            ApplyDebuffToAllEnemies(player, (enemy) =>
            {
                var stun = enemy.gameObject.GetComponent<SymphonyStunEffect>();
                if (stun == null)
                {
                    stun = enemy.gameObject.AddComponent<SymphonyStunEffect>();
                }
                stun.Initialize(enemy, 2f);
            });
        }

        /// <summary>
        /// 332: Shrink enemy bullets -40% for 7s
        /// </summary>
        public static void ShrinkBullets(Player player)
        {
            ApplyDebuffToAllEnemies(player, (enemy) =>
            {
                var shrink = enemy.gameObject.GetComponent<SymphonyShrinkBulletsEffect>();
                if (shrink == null)
                {
                    shrink = enemy.gameObject.AddComponent<SymphonyShrinkBulletsEffect>();
                }
                shrink.Initialize(enemy, 7f, 0.6f); // 0.6 = 40% reduction
            });
        }

        /// <summary>
        /// 333: Apply Darkness debuff for 4s (strongest debuff)
        /// </summary>
        public static void Darkness(Player player)
        {
            ApplyDebuffToAllEnemies(player, (enemy) =>
            {
                var darkness = enemy.gameObject.GetComponent<BubbleEffect>();
                if (darkness == null)
                {
                    darkness = enemy.gameObject.AddComponent<BubbleEffect>();
                }
                darkness.ApplyDarkness(4f);
            });
        }

        private static void ApplyDebuffToAllEnemies(Player player, System.Action<Player> applyDebuff)
        {
            Player[] allPlayers = Object.FindObjectsOfType<Player>();
            foreach (Player enemy in allPlayers)
            {
                if (enemy.playerID != player.playerID)
                {
                    applyDebuff(enemy);
                }
            }
        }
    }

    // Debuff effect components
    public class SymphonySlowEffect : MonoBehaviour
    {
        private Player player;
        private float duration;
        private float multiplier;
        private float originalSpeed;
        private float endTime;

        public void Initialize(Player p, float dur, float mult)
        {
            player = p;
            duration = dur;
            multiplier = mult;
            endTime = Time.time + duration;

            originalSpeed = player.data.stats.movementSpeed;
            player.data.stats.movementSpeed *= multiplier;
        }

        void Update()
        {
            if (Time.time >= endTime)
            {
                player.data.stats.movementSpeed = originalSpeed;
                Destroy(this);
            }
        }

        void OnDestroy()
        {
            if (player != null)
            {
                player.data.stats.movementSpeed = originalSpeed;
            }
        }
    }

    public class SymphonyWeakenEffect : MonoBehaviour
    {
        private Player player;
        private float duration;
        private float multiplier;
        private float originalDamage;
        private float endTime;

        public void Initialize(Player p, float dur, float mult)
        {
            player = p;
            duration = dur;
            multiplier = mult;
            endTime = Time.time + duration;

            var gun = player.data.weaponHandler.gun;
            originalDamage = gun.damage;
            gun.damage *= multiplier;
        }

        void Update()
        {
            if (Time.time >= endTime)
            {
                var gun = player.data.weaponHandler.gun;
                gun.damage = originalDamage;
                Destroy(this);
            }
        }

        void OnDestroy()
        {
            if (player != null)
            {
                var gun = player.data.weaponHandler.gun;
                gun.damage = originalDamage;
            }
        }
    }

    public class SymphonyJumpDebuffEffect : MonoBehaviour
    {
        private Player player;
        private float duration;
        private float multiplier;
        private int originalJumps;
        private float endTime;

        public void Initialize(Player p, float dur, float mult)
        {
            player = p;
            duration = dur;
            multiplier = mult;
            endTime = Time.time + duration;

            originalJumps = (int)player.data.stats.jump;
            player.data.stats.jump = (int)(originalJumps * multiplier);
        }

        void Update()
        {
            if (Time.time >= endTime)
            {
                player.data.stats.jump = originalJumps;
                Destroy(this);
            }
        }

        void OnDestroy()
        {
            if (player != null)
            {
                player.data.stats.jump = originalJumps;
            }
        }
    }

    public class SymphonyReloadDebuffEffect : MonoBehaviour
    {
        private Player player;
        private float duration;
        private float multiplier;
        private float originalReload;
        private float endTime;

        public void Initialize(Player p, float dur, float mult)
        {
            player = p;
            duration = dur;
            multiplier = mult;
            endTime = Time.time + duration;

            var gun = player.data.weaponHandler.gun;
            originalReload = gun.reloadTime;
            gun.reloadTime *= multiplier;
        }

        void Update()
        {
            if (Time.time >= endTime)
            {
                var gun = player.data.weaponHandler.gun;
                gun.reloadTime = originalReload;
                Destroy(this);
            }
        }

        void OnDestroy()
        {
            if (player != null)
            {
                var gun = player.data.weaponHandler.gun;
                gun.reloadTime = originalReload;
            }
        }
    }

    public class SymphonyPoisonEffect : MonoBehaviour
    {
        private Player player;
        private Player attacker;
        private float duration;
        private float damagePerSecond;
        private float endTime;
        private float lastTickTime;
        private float tickInterval = 0.5f;

        public void Initialize(Player p, float dur, float dps, Player atk)
        {
            player = p;
            duration = dur;
            damagePerSecond = dps;
            attacker = atk;
            endTime = Time.time + duration;
            lastTickTime = Time.time;

            CreateVisual();
        }

        void Update()
        {
            if (Time.time >= endTime)
            {
                Destroy(this);
                return;
            }

            if (Time.time - lastTickTime >= tickInterval)
            {
                ApplyDamage();
                lastTickTime = Time.time;
            }
        }

        void ApplyDamage()
        {
            var health = player.data.healthHandler;
            if (health != null)
            {
                Vector2 damage = Vector2.zero;
                health.TakeDamage(damage, player.transform.position, null, attacker, true);
            }
        }

        void CreateVisual()
        {
            // Add green poison visual effect
            GameObject visual = new GameObject("PoisonVisual");
            visual.transform.SetParent(player.transform);
            visual.transform.localPosition = Vector3.zero;

            var sprite = visual.AddComponent<SpriteRenderer>();
            sprite.color = new Color(0.2f, 1f, 0.2f, 0.4f);
            sprite.sortingOrder = 101;
        }
    }

    public class SymphonyVisionDebuffEffect : MonoBehaviour
    {
        private Player player;
        private float duration;
        private float endTime;
        private GameObject visionOverlay;

        public void Initialize(Player p, float dur)
        {
            player = p;
            duration = dur;
            endTime = Time.time + duration;

            CreateVisionOverlay();
        }

        void Update()
        {
            if (Time.time >= endTime)
            {
                Destroy(this);
            }
        }

        void CreateVisionOverlay()
        {
            visionOverlay = new GameObject("VisionOverlay");
            visionOverlay.transform.SetParent(player.transform);
            visionOverlay.transform.localPosition = Vector3.zero;

            var sprite = visionOverlay.AddComponent<SpriteRenderer>();
            sprite.color = new Color(0f, 0f, 0f, 0.6f);
            sprite.sortingOrder = 200;
            visionOverlay.transform.localScale = Vector3.one * 5f;
        }

        void OnDestroy()
        {
            if (visionOverlay != null)
            {
                Destroy(visionOverlay);
            }
        }
    }

    public class SymphonyStunEffect : MonoBehaviour
    {
        private Player player;
        private float duration;
        private float originalSpeed;
        private int originalJumps;
        private float endTime;

        public void Initialize(Player p, float dur)
        {
            player = p;
            duration = dur;
            endTime = Time.time + duration;

            // Completely disable movement and jumping
            originalSpeed = player.data.stats.movementSpeed;
            originalJumps = (int)player.data.stats.jump;

            player.data.stats.movementSpeed = 0f;
            player.data.stats.jump = 0;

            CreateStunVisual();
        }

        void Update()
        {
            if (Time.time >= endTime)
            {
                player.data.stats.movementSpeed = originalSpeed;
                player.data.stats.jump = originalJumps;
                Destroy(this);
            }
        }

        void CreateStunVisual()
        {
            GameObject stunVisual = new GameObject("StunVisual");
            stunVisual.transform.SetParent(player.transform);
            stunVisual.transform.localPosition = new Vector3(0f, 1.5f, 0f);

            var sprite = stunVisual.AddComponent<SpriteRenderer>();
            sprite.color = new Color(1f, 1f, 0f, 0.9f);
            sprite.sortingOrder = 102;
        }

        void OnDestroy()
        {
            if (player != null)
            {
                player.data.stats.movementSpeed = originalSpeed;
                player.data.stats.jump = originalJumps;
            }
        }
    }

    public class SymphonyShrinkBulletsEffect : MonoBehaviour
    {
        private Player player;
        private float duration;
        private float multiplier;
        private float originalSize;
        private float endTime;

        public void Initialize(Player p, float dur, float mult)
        {
            player = p;
            duration = dur;
            multiplier = mult;
            endTime = Time.time + duration;

            var gun = player.data.weaponHandler.gun;
            originalSize = gun.projectileSize;
            gun.projectileSize *= multiplier;
        }

        void Update()
        {
            if (Time.time >= endTime)
            {
                var gun = player.data.weaponHandler.gun;
                gun.projectileSize = originalSize;
                Destroy(this);
            }
        }

        void OnDestroy()
        {
            if (player != null)
            {
                var gun = player.data.weaponHandler.gun;
                gun.projectileSize = originalSize;
            }
        }
    }
}
