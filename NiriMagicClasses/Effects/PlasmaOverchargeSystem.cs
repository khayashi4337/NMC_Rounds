using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Plasma Overcharge System
    /// Accumulates charge over time, uses shield to load charge into next shot
    /// </summary>
    public class PlasmaOverchargeSystem : MonoBehaviour
    {
        private Player ownerPlayer;
        private Block playerBlock;
        private Gun playerGun;

        // Charge settings
        public int maxChargeLevel = 5;
        public float chargeRate = 1f; // Charges per second

        // Current state
        private float currentCharge = 0f;
        private int loadedChargeLevel = 0; // Charge level loaded into next shot
        private bool hasLoadedShot = false;

        // Visual feedback
        private GameObject chargeIndicator;
        private SpriteRenderer indicatorRenderer;
        private List<GameObject> chargeParticles = new List<GameObject>();

        // Charge bar
        private GameObject chargeBarBackground;
        private SpriteRenderer barBackgroundRenderer;
        private List<GameObject> chargeSegments = new List<GameObject>();

        void Start()
        {
            ownerPlayer = GetComponent<Player>();
            if (ownerPlayer == null)
            {
                Destroy(this);
                return;
            }

            playerBlock = ownerPlayer.GetComponent<Block>();
            playerGun = ownerPlayer.GetComponent<Gun>();

            CreateChargeIndicator();
            CreateChargeBar();
        }

        void Update()
        {
            if (ownerPlayer == null || playerBlock == null) return;

            // Accumulate charge over time (only if not at max)
            if (currentCharge < maxChargeLevel)
            {
                currentCharge += chargeRate * Time.deltaTime;
                currentCharge = Mathf.Min(currentCharge, maxChargeLevel);
            }

            // Check if shield (block) was used
            if (playerBlock.IsBlocking() && GetChargeLevel() > 0)
            {
                TryLoadCharge();
            }

            UpdateChargeVisuals();
        }

        private void CreateChargeIndicator()
        {
            // Create charge indicator above player
            chargeIndicator = new GameObject("PlasmaChargeIndicator");
            chargeIndicator.transform.SetParent(transform);
            chargeIndicator.transform.localPosition = new Vector3(0f, 1.5f, 0f);

            indicatorRenderer = chargeIndicator.AddComponent<SpriteRenderer>();
            indicatorRenderer.sprite = PlasmaVisuals.CircleSprite; // Use cached sprite
            indicatorRenderer.color = new Color(0.2f, 0.5f, 1f, 0f);
            indicatorRenderer.sortingOrder = 100;
            chargeIndicator.transform.localScale = Vector3.zero;
        }

        private void CreateChargeBar()
        {
            // Create charge bar container
            chargeBarBackground = new GameObject("ChargeBarBackground");
            chargeBarBackground.transform.SetParent(transform);
            chargeBarBackground.transform.localPosition = new Vector3(0f, 2.2f, 0f);

            // Background bar
            barBackgroundRenderer = chargeBarBackground.AddComponent<SpriteRenderer>();
            barBackgroundRenderer.sprite = PlasmaVisuals.BarSprite; // Use cached sprite
            barBackgroundRenderer.color = new Color(0.1f, 0.1f, 0.15f, 0.7f);
            barBackgroundRenderer.sortingOrder = 100;
            chargeBarBackground.transform.localScale = new Vector3(2f, 0.35f, 1f);

            // Create segments for each charge level
            float segmentWidth = 2f / maxChargeLevel;
            for (int i = 0; i < maxChargeLevel; i++)
            {
                GameObject segment = new GameObject($"ChargeSegment_{i}");
                segment.transform.SetParent(chargeBarBackground.transform);

                float xPos = -1f + (i * segmentWidth) + (segmentWidth / 2f);
                segment.transform.localPosition = new Vector3(xPos, 0f, -0.01f);
                segment.transform.localScale = new Vector3(segmentWidth * 0.9f, 0.8f, 1f);

                var segmentRenderer = segment.AddComponent<SpriteRenderer>();
                segmentRenderer.sprite = PlasmaVisuals.BarSprite; // Use cached sprite
                segmentRenderer.color = new Color(0.2f, 0.5f, 1f, 0f);
                segmentRenderer.sortingOrder = 101;

                chargeSegments.Add(segment);
            }
        }

        private int GetChargeLevel()
        {
            return Mathf.FloorToInt(currentCharge);
        }

        private void TryLoadCharge()
        {
            int currentLevel = GetChargeLevel();

            if (currentLevel == 0) return; // No charge to load

            // If already has loaded shot, overwrite with higher charge level
            if (hasLoadedShot)
            {
                if (currentLevel > loadedChargeLevel)
                {
                    loadedChargeLevel = currentLevel;
                    currentCharge = 0f;
                    FlashLoadEffect();
                }
            }
            else
            {
                // Load new charge
                loadedChargeLevel = currentLevel;
                hasLoadedShot = true;
                currentCharge = 0f;
                FlashLoadEffect();
            }

            // Hook into gun shooting
            if (playerGun != null && !playerGun.gameObject.GetComponent<PlasmaOverchargeShot>())
            {
                playerGun.gameObject.AddComponent<PlasmaOverchargeShot>().Initialize(this);
            }
        }

        private void FlashLoadEffect()
        {
            // Visual/audio feedback for loading charge
            StartCoroutine(FlashEffect());
        }

        private IEnumerator FlashEffect()
        {
            if (indicatorRenderer != null)
            {
                Color originalColor = indicatorRenderer.color;
                indicatorRenderer.color = new Color(1f, 1f, 0f, 1f); // Bright yellow flash

                yield return new WaitForSeconds(0.1f);

                indicatorRenderer.color = originalColor;
            }
        }

        private void UpdateChargeVisuals()
        {
            if (indicatorRenderer == null) return;

            int level = GetChargeLevel();

            // Show current charge level or loaded charge level
            int displayLevel = hasLoadedShot ? loadedChargeLevel : level;

            if (displayLevel > 0)
            {
                // Scale and alpha based on charge level
                float scale = 0.3f + (displayLevel / (float)maxChargeLevel) * 0.6f;
                chargeIndicator.transform.localScale = Vector3.one * scale;

                // Color intensity based on charge level with pulsing for loaded shots
                float alpha = hasLoadedShot ? 0.9f : 0.5f;
                if (hasLoadedShot)
                {
                    // Pulsing effect for loaded shots
                    alpha *= (0.85f + Mathf.Sin(Time.time * 6f) * 0.15f);
                }

                Color chargeColor = PlasmaVisuals.GetChargeColor(displayLevel);
                chargeColor.a = alpha;
                indicatorRenderer.color = chargeColor;
            }
            else
            {
                chargeIndicator.transform.localScale = Vector3.zero;
            }

            // Update charge bar segments
            UpdateChargeBar();
        }

        private void UpdateChargeBar()
        {
            if (chargeSegments.Count == 0) return;

            // Update each segment based on current charge
            for (int i = 0; i < chargeSegments.Count; i++)
            {
                if (chargeSegments[i] == null) continue;

                var renderer = chargeSegments[i].GetComponent<SpriteRenderer>();
                if (renderer == null) continue;

                // Determine if this segment should be lit
                int displayLevel = hasLoadedShot ? loadedChargeLevel : GetChargeLevel();

                // Partial fill for current charging segment
                float alpha = 0f;
                if (i < displayLevel)
                {
                    alpha = 0.9f; // Fully charged
                }
                else if (i == displayLevel && !hasLoadedShot)
                {
                    // Partial charge in current segment with pulsing effect
                    float partialCharge = currentCharge - displayLevel;
                    float pulse = 1f + Mathf.Sin(Time.time * 8f) * 0.15f;
                    alpha = partialCharge * 0.7f * pulse;
                }

                // Use enhanced color palette
                Color segmentColor = PlasmaVisuals.GetChargeColor(i + 1);
                segmentColor.a = alpha;
                renderer.color = segmentColor;
            }
        }

        public int ConsumeLoadedCharge()
        {
            int level = loadedChargeLevel;
            loadedChargeLevel = 0;
            hasLoadedShot = false;
            return level;
        }

        public bool HasLoadedShot()
        {
            return hasLoadedShot;
        }

        void OnDestroy()
        {
            if (chargeIndicator != null)
            {
                Destroy(chargeIndicator);
            }

            if (chargeBarBackground != null)
            {
                Destroy(chargeBarBackground);
            }

            foreach (var segment in chargeSegments)
            {
                if (segment != null)
                {
                    Destroy(segment);
                }
            }
            chargeSegments.Clear();

            foreach (var particle in chargeParticles)
            {
                if (particle != null)
                {
                    Destroy(particle);
                }
            }
            chargeParticles.Clear();
        }
    }

    /// <summary>
    /// Component attached to Gun to intercept shots and apply overcharge effects
    /// </summary>
    public class PlasmaOverchargeShot : MonoBehaviour
    {
        private PlasmaOverchargeSystem overchargeSystem;
        private Gun gun;

        public void Initialize(PlasmaOverchargeSystem system)
        {
            overchargeSystem = system;
            gun = GetComponent<Gun>();
        }

        void Update()
        {
            // Check if gun just fired and has loaded charge
            if (overchargeSystem != null && overchargeSystem.HasLoadedShot())
            {
                // We need to hook into the projectile spawn
                // This will be handled by ProjectileHit patches
            }
        }
    }
}
