using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Symphony note slot system - collects notes and triggers melodies
    /// </summary>
    public class NoteSlotSystem : MonoBehaviour
    {
        private Player ownerPlayer;
        private CharacterStatModifiers stats;

        // Note slots
        private int slotCount = 3; // Default 3 slots
        private List<int> currentNotes = new List<int>(); // 1=w, 2=jump, 3=shield

        // Note types enabled
        private bool hasNote1 = true; // w (always enabled)
        private bool hasNote2 = true; // jump (always enabled)
        private bool hasNote3 = false; // shield (unlocked by Uncommon card)

        // Performance state
        private bool isPerforming = false;
        private float performanceEndTime = 0f;
        private float performanceDuration = 8f; // Default 8 seconds

        // Input tracking
        private bool wasBlockPressed = false;

        // Visual feedback
        private GameObject slotVisual;
        private List<GameObject> noteVisuals = new List<GameObject>();

        void Start()
        {
            ownerPlayer = GetComponent<Player>();
            if (ownerPlayer == null)
            {
                Destroy(this);
                return;
            }

            stats = ownerPlayer.data.stats;
            CreateSlotVisual();
        }

        /// <summary>
        /// Enable note type 3 (shield input)
        /// </summary>
        public void EnableNote3()
        {
            hasNote3 = true;
        }

        /// <summary>
        /// Reduce performance duration
        /// </summary>
        public void ReducePerformanceDuration(float reduction)
        {
            performanceDuration -= reduction;
            if (performanceDuration < 1f) performanceDuration = 1f; // Minimum 1 second
        }

        void Update()
        {
            if (ownerPlayer == null) return;

            // Check if performance is ongoing
            if (isPerforming)
            {
                if (Time.time >= performanceEndTime)
                {
                    EndPerformance();
                }
                return; // Don't accept new notes during performance
            }

            // Detect note inputs
            DetectNoteInputs();

            // Update visual
            UpdateNoteVisuals();
        }

        private void DetectNoteInputs()
        {
            // Note 1: W key (forward movement)
            if (hasNote1 && Input.GetKeyDown(KeyCode.W))
            {
                AddNote(1);
            }

            // Note 2: Space key (jump)
            if (hasNote2 && Input.GetKeyDown(KeyCode.Space))
            {
                AddNote(2);
            }

            // Note 3: Shield (right mouse button)
            if (hasNote3)
            {
                bool isBlockPressed = Input.GetMouseButton(1); // Right mouse button
                if (isBlockPressed && !wasBlockPressed)
                {
                    AddNote(3);
                }
                wasBlockPressed = isBlockPressed;
            }
        }

        private void AddNote(int noteType)
        {
            if (isPerforming) return;
            if (currentNotes.Count >= slotCount) return;

            currentNotes.Add(noteType);
            Debug.Log($"[Symphony] Added note {noteType} to slot {currentNotes.Count}/{slotCount}");

            // Check if slots are full
            if (currentNotes.Count >= slotCount)
            {
                PerformMelody();
            }
        }

        private void PerformMelody()
        {
            // Convert notes to pattern
            int pattern = NotesToPattern(currentNotes);

            Debug.Log($"[Symphony] Performing melody: {string.Join("", currentNotes)} (pattern {pattern})");

            // Trigger effect based on pattern
            TriggerEffect(pattern);

            // Start performance (blocks new notes)
            isPerforming = true;
            performanceEndTime = Time.time + performanceDuration;
        }

        private int NotesToPattern(List<int> notes)
        {
            // Convert list of notes to a pattern number
            // 111 = 111, 112 = 112, 333 = 333, etc.
            int pattern = 0;
            for (int i = 0; i < notes.Count; i++)
            {
                pattern = pattern * 10 + notes[i];
            }
            return pattern;
        }

        private void TriggerEffect(int pattern)
        {
            switch (pattern)
            {
                // Buff patterns (1xx)
                case 111: Effect_Regeneration(); break;
                case 112: Effect_SpeedBoost(); break;
                case 113: Effect_ShieldRefresh(); break;
                case 121: Effect_AttackSpeedBoost(); break;
                case 122: Effect_DamageBoost(); break;
                case 123: Effect_BulletSizeBoost(); break;
                case 131: Effect_BlockReset(); break;
                case 132: Effect_ReloadBoost(); break;
                case 133: Effect_HealthBoost(); break;

                // Attack patterns (2xx)
                case 211: Effect_SonicBeam(); break;
                case 212: Effect_SonicBurst(); break;
                case 213: Effect_TargetedNotes(); break;
                case 221: Effect_HomingNotes(); break;
                case 222: Effect_DamageField(); break;
                case 223: Effect_ExplosiveNote(); break;
                case 231: Effect_RandomNotes(); break;
                case 232: Effect_CircleNotes(); break;
                case 233: Effect_GiantNote(); break;

                // Debuff patterns (3xx)
                case 311: Effect_SlowEnemies(); break;
                case 312: Effect_WeakenEnemies(); break;
                case 313: Effect_ReduceJump(); break;
                case 321: Effect_SlowReload(); break;
                case 322: Effect_PoisonEnemies(); break;
                case 323: Effect_ReduceVision(); break;
                case 331: Effect_StunEnemies(); break;
                case 332: Effect_ShrinkBullets(); break;
                case 333: Effect_Darkness(); break;

                default:
                    Debug.LogWarning($"[Symphony] Unknown pattern: {pattern}");
                    break;
            }
        }

        // Buff Effects (1xx)
        private void Effect_Regeneration()
        {
            var regen = ownerPlayer.gameObject.AddComponent<SymphonyRegenEffect>();
            regen.Initialize(ownerPlayer, 5f, 7f);
        }

        private void Effect_SpeedBoost()
        {
            var speed = ownerPlayer.gameObject.AddComponent<SymphonySpeedEffect>();
            speed.Initialize(ownerPlayer, 14f, 1.3f);
        }

        private void Effect_ShieldRefresh()
        {
            // Reset block cooldown
            var block = ownerPlayer.data.block;
            if (block != null)
            {
                block.counter = 0;
                Debug.Log("[Symphony] Shield refreshed!");
            }
        }

        private void Effect_AttackSpeedBoost()
        {
            var attackSpeed = ownerPlayer.gameObject.AddComponent<SymphonyAttackSpeedEffect>();
            attackSpeed.Initialize(ownerPlayer, 7f, 0.6f); // 0.6 = +40% speed
        }

        private void Effect_DamageBoost()
        {
            var damage = ownerPlayer.gameObject.AddComponent<SymphonyDamageEffect>();
            damage.Initialize(ownerPlayer, 10f, 1.25f);
        }

        private void Effect_BulletSizeBoost()
        {
            var size = ownerPlayer.gameObject.AddComponent<SymphonyBulletSizeEffect>();
            size.Initialize(ownerPlayer, 7f, 1.5f);
        }

        private void Effect_BlockReset()
        {
            // Reset block + add reflection for next block
            var block = ownerPlayer.data.block;
            if (block != null)
            {
                block.counter = 0;
                var reflect = ownerPlayer.gameObject.AddComponent<SymphonyBlockReflectEffect>();
                reflect.Initialize(ownerPlayer, 5f);
            }
        }

        private void Effect_ReloadBoost()
        {
            var reload = ownerPlayer.gameObject.AddComponent<SymphonyReloadEffect>();
            reload.Initialize(ownerPlayer, 10f, 0.5f); // 0.5 = +50% reload speed
        }

        private void Effect_HealthBoost()
        {
            var health = ownerPlayer.gameObject.AddComponent<SymphonyHealthEffect>();
            health.Initialize(ownerPlayer, 7f, 0.5f); // 50% HP increase
        }

        // Attack Effects (2xx)
        private void Effect_SonicBeam()
        {
            SymphonyAttackEffects.SonicBeam(ownerPlayer);
        }

        private void Effect_SonicBurst()
        {
            SymphonyAttackEffects.SonicBurst(ownerPlayer);
        }

        private void Effect_TargetedNotes()
        {
            SymphonyAttackEffects.TargetedNotes(ownerPlayer);
        }

        private void Effect_HomingNotes()
        {
            SymphonyAttackEffects.HomingNotes(ownerPlayer);
        }

        private void Effect_DamageField()
        {
            SymphonyAttackEffects.DamageField(ownerPlayer);
        }

        private void Effect_ExplosiveNote()
        {
            SymphonyAttackEffects.ExplosiveNote(ownerPlayer);
        }

        private void Effect_RandomNotes()
        {
            SymphonyAttackEffects.RandomNotes(ownerPlayer);
        }

        private void Effect_CircleNotes()
        {
            SymphonyAttackEffects.CircleNotes(ownerPlayer);
        }

        private void Effect_GiantNote()
        {
            SymphonyAttackEffects.GiantNote(ownerPlayer);
        }

        // Debuff Effects (3xx)
        private void Effect_SlowEnemies()
        {
            SymphonyDebuffEffects.SlowEnemies(ownerPlayer);
        }

        private void Effect_WeakenEnemies()
        {
            SymphonyDebuffEffects.WeakenEnemies(ownerPlayer);
        }

        private void Effect_ReduceJump()
        {
            SymphonyDebuffEffects.ReduceJump(ownerPlayer);
        }

        private void Effect_SlowReload()
        {
            SymphonyDebuffEffects.SlowReload(ownerPlayer);
        }

        private void Effect_PoisonEnemies()
        {
            SymphonyDebuffEffects.PoisonEnemies(ownerPlayer);
        }

        private void Effect_ReduceVision()
        {
            SymphonyDebuffEffects.ReduceVision(ownerPlayer);
        }

        private void Effect_StunEnemies()
        {
            SymphonyDebuffEffects.StunEnemies(ownerPlayer);
        }

        private void Effect_ShrinkBullets()
        {
            SymphonyDebuffEffects.ShrinkBullets(ownerPlayer);
        }

        private void Effect_Darkness()
        {
            SymphonyDebuffEffects.Darkness(ownerPlayer);
        }

        private void EndPerformance()
        {
            isPerforming = false;
            currentNotes.Clear();
            Debug.Log("[Symphony] Performance ended, slots cleared");
        }

        private void CreateSlotVisual()
        {
            // Create UI element to show note slots
            slotVisual = new GameObject("SymphonySlots");
            slotVisual.transform.SetParent(ownerPlayer.transform);
            slotVisual.transform.localPosition = new Vector3(0f, 2f, 0f);

            UpdateSlotVisual();
        }

        private void UpdateSlotVisual()
        {
            // Clear existing visuals
            foreach (var visual in noteVisuals)
            {
                if (visual != null) Destroy(visual);
            }
            noteVisuals.Clear();

            // Create slot visuals
            for (int i = 0; i < slotCount; i++)
            {
                GameObject slot = new GameObject($"Slot{i}");
                slot.transform.SetParent(slotVisual.transform);
                slot.transform.localPosition = new Vector3((i - slotCount / 2f) * 0.5f, 0f, 0f);

                var spriteRenderer = slot.AddComponent<SpriteRenderer>();
                spriteRenderer.sprite = CreateSlotSprite();
                spriteRenderer.color = new Color(0.8f, 0.8f, 0.8f, 0.5f);
                spriteRenderer.sortingOrder = 200;
                slot.transform.localScale = Vector3.one * 0.6f; // Increased from 0.3 to 0.6 (2x larger)

                noteVisuals.Add(slot);
            }
        }

        private void UpdateNoteVisuals()
        {
            for (int i = 0; i < noteVisuals.Count; i++)
            {
                if (noteVisuals[i] == null) continue;

                var spriteRenderer = noteVisuals[i].GetComponent<SpriteRenderer>();
                if (i < currentNotes.Count)
                {
                    // Show filled slot
                    Color noteColor = GetNoteColor(currentNotes[i]);
                    spriteRenderer.color = noteColor;
                }
                else
                {
                    // Show empty slot
                    spriteRenderer.color = new Color(0.8f, 0.8f, 0.8f, 0.5f);
                }
            }
        }

        private Color GetNoteColor(int noteType)
        {
            switch (noteType)
            {
                case 1: return new Color(0.2f, 1f, 0.2f, 1f); // Bright green (buff)
                case 2: return new Color(1f, 0.2f, 0.2f, 1f); // Bright red (attack)
                case 3: return new Color(0.7f, 0.2f, 1f, 1f); // Bright purple (debuff)
                default: return Color.white;
            }
        }

        private Sprite CreateSlotSprite()
        {
            int size = 32;
            Texture2D texture = new Texture2D(size, size);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    // Create square with border
                    if (x < 2 || x >= size - 2 || y < 2 || y >= size - 2)
                    {
                        texture.SetPixel(x, y, Color.white);
                    }
                    else
                    {
                        texture.SetPixel(x, y, new Color(0, 0, 0, 0.5f));
                    }
                }
            }
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32);
        }

        void OnDestroy()
        {
            if (slotVisual != null)
            {
                Destroy(slotVisual);
            }
        }
    }

    // Temporary effect components (basic implementations)
    public class SymphonyRegenEffect : MonoBehaviour
    {
        private Player player;
        private float duration;
        private float healPerSecond;
        private float endTime;

        public void Initialize(Player p, float dur, float hps)
        {
            player = p;
            duration = dur;
            healPerSecond = hps;
            endTime = Time.time + duration;

            InvokeRepeating("Heal", 0f, 1f);
        }

        void Heal()
        {
            if (Time.time >= endTime)
            {
                Destroy(this);
                return;
            }

            var health = player.data.healthHandler;
            if (health != null)
            {
                health.Heal(healPerSecond);
            }
        }
    }

    public class SymphonySpeedEffect : MonoBehaviour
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

    public class SymphonyAttackSpeedEffect : MonoBehaviour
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

            var gun = player.data.weaponHandler.gun;
            originalSpeed = gun.attackSpeed;
            gun.attackSpeed *= multiplier;
        }

        void Update()
        {
            if (Time.time >= endTime)
            {
                var gun = player.data.weaponHandler.gun;
                gun.attackSpeed = originalSpeed;
                Destroy(this);
            }
        }

        void OnDestroy()
        {
            if (player != null)
            {
                var gun = player.data.weaponHandler.gun;
                gun.attackSpeed = originalSpeed;
            }
        }
    }

    public class SymphonyDamageEffect : MonoBehaviour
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

    public class SymphonyBulletSizeEffect : MonoBehaviour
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

    public class SymphonyBlockReflectEffect : MonoBehaviour
    {
        private Player player;
        private float duration;
        private float endTime;
        private bool hasReflected = false;

        public void Initialize(Player p, float dur)
        {
            player = p;
            duration = dur;
            endTime = Time.time + duration;

            var block = player.data.block;
            if (block != null)
            {
                block.BlockAction += OnBlock;
            }
        }

        private void OnBlock(BlockTrigger.BlockTriggerType trigger)
        {
            if (hasReflected) return;

            // TODO: Add reflection damage
            Debug.Log("[Symphony] Block reflection triggered!");
            hasReflected = true;
            Destroy(this);
        }

        void Update()
        {
            if (Time.time >= endTime)
            {
                Destroy(this);
            }
        }

        void OnDestroy()
        {
            if (player != null)
            {
                var block = player.data.block;
                if (block != null)
                {
                    block.BlockAction -= OnBlock;
                }
            }
        }
    }

    public class SymphonyReloadEffect : MonoBehaviour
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

    public class SymphonyHealthEffect : MonoBehaviour
    {
        private Player player;
        private float duration;
        private float healthMultiplier; // Percentage increase (0.5 = 50%)
        private float endTime;
        private float originalMaxHealth;

        public void Initialize(Player p, float dur, float multiplier)
        {
            player = p;
            duration = dur;
            healthMultiplier = multiplier;
            endTime = Time.time + duration;

            // Store original max HP
            originalMaxHealth = player.data.maxHealth;

            // Calculate bonus HP based on percentage
            float bonusHealth = originalMaxHealth * healthMultiplier;

            // Increase max HP
            player.data.maxHealth += bonusHealth;

            // Heal the bonus amount
            player.data.healthHandler.Heal(bonusHealth);
        }

        void Update()
        {
            if (Time.time >= endTime)
            {
                RemoveHealthBonus();
                Destroy(this);
            }
        }

        private void RemoveHealthBonus()
        {
            if (player == null) return;

            // Get current HP percentage
            float currentHP = player.data.health;
            float currentMaxHP = player.data.maxHealth;
            float hpPercentage = currentHP / currentMaxHP;

            // Restore original max HP
            player.data.maxHealth = originalMaxHealth;

            // Calculate new current HP based on percentage
            float newCurrentHP = originalMaxHealth * hpPercentage;

            // If new HP would be different, adjust it
            if (newCurrentHP < currentHP)
            {
                // Need to reduce HP
                float excessHP = currentHP - newCurrentHP;
                Vector2 damage = new Vector2(excessHP, 0f);
                player.data.healthHandler.TakeDamage(damage, player.transform.position, null, null, true);
            }
            else if (newCurrentHP > currentHP)
            {
                // Need to increase HP (rare case)
                float healAmount = newCurrentHP - currentHP;
                player.data.healthHandler.Heal(healAmount);
            }
        }

        void OnDestroy()
        {
            RemoveHealthBonus();
        }
    }
}
