using UnityEngine;
using System.Collections;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Manages all bubble debuff effects on a player
    /// Can have multiple effects active at once
    /// </summary>
    public class BubbleEffect : MonoBehaviour
    {
        private Player targetPlayer;
        private CharacterStatModifiers statModifiers;

        // Active effect trackers
        private Coroutine freezeCoroutine;
        private Coroutine saltCoroutine;
        private Coroutine darknessCoroutine;
        private Coroutine erosionCoroutine;

        // Visual effects
        private GameObject freezeVisual;
        private GameObject saltVisual;
        private GameObject darknessVisual;
        private GameObject erosionVisual;

        void Awake()
        {
            targetPlayer = GetComponent<Player>();
            statModifiers = GetComponent<CharacterStatModifiers>();
        }

        /// <summary>
        /// Apply Freeze debuff - reduces movement speed
        /// </summary>
        public void ApplyFreeze(float duration, float slowMultiplier)
        {
            if (freezeCoroutine != null)
            {
                StopCoroutine(freezeCoroutine);
            }
            freezeCoroutine = StartCoroutine(FreezeEffect(duration, slowMultiplier));
        }

        /// <summary>
        /// Apply Salt debuff - continuous DoT
        /// </summary>
        public void ApplySalt(float duration, float damagePerSecond, Player attacker)
        {
            if (saltCoroutine != null)
            {
                StopCoroutine(saltCoroutine);
            }
            saltCoroutine = StartCoroutine(SaltEffect(duration, damagePerSecond, attacker));
        }

        /// <summary>
        /// Apply Darkness debuff - vision reduction
        /// </summary>
        public void ApplyDarkness(float duration)
        {
            if (darknessCoroutine != null)
            {
                StopCoroutine(darknessCoroutine);
            }
            darknessCoroutine = StartCoroutine(DarknessEffect(duration));
        }

        /// <summary>
        /// Apply Erosion debuff - strong DoT
        /// </summary>
        public void ApplyErosion(float duration, float damagePerSecond, Player attacker)
        {
            if (erosionCoroutine != null)
            {
                StopCoroutine(erosionCoroutine);
            }
            erosionCoroutine = StartCoroutine(ErosionEffect(duration, damagePerSecond, attacker));
        }

        private IEnumerator FreezeEffect(float duration, float slowMultiplier)
        {
            // Create visual
            CreateFreezeVisual();

            // Apply slow
            float originalSpeed = statModifiers.movementSpeed;
            statModifiers.movementSpeed *= slowMultiplier;

            yield return new WaitForSeconds(duration);

            // Restore speed
            statModifiers.movementSpeed = originalSpeed;

            // Remove visual
            if (freezeVisual != null)
            {
                Destroy(freezeVisual);
            }
        }

        private IEnumerator SaltEffect(float duration, float damagePerSecond, Player attacker)
        {
            // Create visual
            CreateSaltVisual();

            float elapsed = 0f;
            float damageInterval = 0.5f; // Deal damage every 0.5 seconds
            float damagePerTick = damagePerSecond * damageInterval;

            while (elapsed < duration)
            {
                // Deal damage
                var healthHandler = targetPlayer.GetComponent<HealthHandler>();
                if (healthHandler != null)
                {
                    healthHandler.TakeDamage(Vector2.zero, targetPlayer.transform.position, null, attacker);
                }

                yield return new WaitForSeconds(damageInterval);
                elapsed += damageInterval;
            }

            // Remove visual
            if (saltVisual != null)
            {
                Destroy(saltVisual);
            }
        }

        private IEnumerator DarknessEffect(float duration)
        {
            // Create darkness overlay
            CreateDarknessVisual();

            yield return new WaitForSeconds(duration);

            // Remove visual
            if (darknessVisual != null)
            {
                Destroy(darknessVisual);
            }
        }

        private IEnumerator ErosionEffect(float duration, float damagePerSecond, Player attacker)
        {
            // Create visual
            CreateErosionVisual();

            float elapsed = 0f;
            float damageInterval = 0.25f; // Deal damage every 0.25 seconds
            float damagePerTick = damagePerSecond * damageInterval;

            while (elapsed < duration)
            {
                // Deal damage
                var healthHandler = targetPlayer.GetComponent<HealthHandler>();
                if (healthHandler != null)
                {
                    healthHandler.TakeDamage(Vector2.zero, targetPlayer.transform.position, null, attacker);
                }

                yield return new WaitForSeconds(damageInterval);
                elapsed += damageInterval;
            }

            // Remove visual
            if (erosionVisual != null)
            {
                Destroy(erosionVisual);
            }
        }

        private void CreateFreezeVisual()
        {
            if (freezeVisual != null) Destroy(freezeVisual);

            freezeVisual = new GameObject("FreezeEffect_Visual");
            freezeVisual.transform.SetParent(targetPlayer.transform);
            freezeVisual.transform.localPosition = Vector3.zero;

            var spriteRenderer = freezeVisual.AddComponent<SpriteRenderer>();
            spriteRenderer.color = new Color(0.6f, 0.9f, 1f, 0.5f); // Light blue
            spriteRenderer.sortingOrder = 100;

            // Create ice texture
            var texture = CreateCircleTexture(48, new Color(0.6f, 0.9f, 1f, 0.6f));
            spriteRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, 48, 48), new Vector2(0.5f, 0.5f), 32);
        }

        private void CreateSaltVisual()
        {
            if (saltVisual != null) Destroy(saltVisual);

            saltVisual = new GameObject("SaltEffect_Visual");
            saltVisual.transform.SetParent(targetPlayer.transform);
            saltVisual.transform.localPosition = Vector3.zero;

            var spriteRenderer = saltVisual.AddComponent<SpriteRenderer>();
            spriteRenderer.color = new Color(0.9f, 0.9f, 1f, 0.4f); // White-ish
            spriteRenderer.sortingOrder = 100;

            var texture = CreateCircleTexture(48, new Color(0.9f, 0.9f, 1f, 0.5f));
            spriteRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, 48, 48), new Vector2(0.5f, 0.5f), 32);

            // Add pulsing
            var pulser = saltVisual.AddComponent<EffectPulse>();
        }

        private void CreateDarknessVisual()
        {
            if (darknessVisual != null) Destroy(darknessVisual);

            darknessVisual = new GameObject("DarknessEffect_Visual");
            darknessVisual.transform.SetParent(targetPlayer.transform);
            darknessVisual.transform.localPosition = Vector3.zero;

            var spriteRenderer = darknessVisual.AddComponent<SpriteRenderer>();
            spriteRenderer.color = new Color(0.1f, 0.1f, 0.2f, 0.7f); // Very dark
            spriteRenderer.sortingOrder = 500; // Very high to obscure vision

            // Larger circle for vision reduction
            var texture = CreateCircleTexture(128, new Color(0.1f, 0.1f, 0.2f, 0.8f));
            spriteRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f), 16);
        }

        private void CreateErosionVisual()
        {
            if (erosionVisual != null) Destroy(erosionVisual);

            erosionVisual = new GameObject("ErosionEffect_Visual");
            erosionVisual.transform.SetParent(targetPlayer.transform);
            erosionVisual.transform.localPosition = Vector3.zero;

            var spriteRenderer = erosionVisual.AddComponent<SpriteRenderer>();
            spriteRenderer.color = new Color(0.3f, 0.5f, 0.7f, 0.6f); // Medium blue
            spriteRenderer.sortingOrder = 100;

            var texture = CreateCircleTexture(48, new Color(0.3f, 0.5f, 0.7f, 0.7f));
            spriteRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, 48, 48), new Vector2(0.5f, 0.5f), 32);

            // Add strong pulsing
            var pulser = erosionVisual.AddComponent<EffectPulse>();
            pulser.pulseSpeed = 4f;
            pulser.pulseAmount = 0.3f;
        }

        private Texture2D CreateCircleTexture(int size, Color color)
        {
            var texture = new Texture2D(size, size);
            float center = size / 2f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    float alpha = distance < center * 0.8f ? color.a : (color.a * (1f - (distance - center * 0.8f) / (center * 0.2f)));
                    alpha = Mathf.Max(0, alpha);
                    texture.SetPixel(x, y, new Color(color.r, color.g, color.b, alpha));
                }
            }

            texture.Apply();
            return texture;
        }

        void OnDestroy()
        {
            if (freezeVisual != null) Destroy(freezeVisual);
            if (saltVisual != null) Destroy(saltVisual);
            if (darknessVisual != null) Destroy(darknessVisual);
            if (erosionVisual != null) Destroy(erosionVisual);
        }
    }

    /// <summary>
    /// Simple pulsing effect for visuals
    /// </summary>
    public class EffectPulse : MonoBehaviour
    {
        public float pulseSpeed = 2f;
        public float pulseAmount = 0.15f;
        private float pulseTimer = 0f;

        void Update()
        {
            pulseTimer += Time.deltaTime * pulseSpeed;
            float scale = 1f + Mathf.Sin(pulseTimer) * pulseAmount;
            transform.localScale = Vector3.one * scale;
        }
    }
}
