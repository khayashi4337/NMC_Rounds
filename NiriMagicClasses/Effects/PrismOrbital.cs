using UnityEngine;
using System.Collections.Generic;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Creates orbiting prisms around the player that reflect bullets into rainbow beams
    /// </summary>
    public class PrismOrbital : MonoBehaviour
    {
        private Player ownerPlayer;
        private List<GameObject> prisms = new List<GameObject>();
        private CharacterData characterData;

        // Orbital parameters
        public int prismCount = 3;
        public float baseOrbitRadius = 1.8f; // Base radius
        public float orbitSpeed = 90f; // degrees per second
        private float currentAngle = 0f;

        // Rainbow beam parameters
        public float beamDamagePercent = 0.07f; // 7% of bullet damage
        public float beamDuration = 0.15f; // Shorter duration
        public float beamSpeed = 100f; // Infinite-like speed

        // Charging and repositioning parameters
        private bool isCharging = false;
        private float chargeStartTime = 0f;
        private float chargeDuration = 0.5f;
        private Vector3 fireDirection = Vector3.zero;
        private List<Vector3> chargeTargetPositions = new List<Vector3>();
        private List<Vector3> originalPositions = new List<Vector3>();

        // Return animation parameters
        private bool isReturning = false;
        private List<float> prismReturnStartTimes = new List<float>();
        private float baseReturnDuration = 0.3f; // Base time to smoothly return to orbit

        // Cooldown to prevent spam
        private float cooldownTime = 1.5f; // Cooldown between activations
        private float lastActivationTime = -999f; // Last activation time

        void Start()
        {
            ownerPlayer = GetComponent<Player>();
            if (ownerPlayer == null)
            {
                Destroy(this);
                return;
            }

            characterData = ownerPlayer.data;

            CreatePrisms();

            // Subscribe to block events
            var block = ownerPlayer.data.block;
            if (block != null)
            {
                block.BlockAction += OnBlockTriggered;
            }
        }

        private void CreatePrisms()
        {
            for (int i = 0; i < prismCount; i++)
            {
                float angle = (360f / prismCount) * i;
                GameObject prism = CreatePrism(angle, i);
                prisms.Add(prism);
            }
        }

        public void RebuildPrisms()
        {
            // Destroy existing prisms
            foreach (var prism in prisms)
            {
                if (prism != null)
                {
                    Destroy(prism);
                }
            }
            prisms.Clear();

            // Create new prisms with updated count
            CreatePrisms();
        }

        private GameObject CreatePrism(float angleOffset, int index)
        {
            GameObject prism = new GameObject($"Prism_{angleOffset}");
            // DO NOT set parent - keep prism independent to avoid being treated as part of player body
            // prism.transform.SetParent(transform);

            // Set to specific layer for collision filtering
            // Layer 0 = Default, but we'll use trigger for selective collision
            prism.layer = 0;

            // Add visual representation
            var spriteRenderer = prism.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = CreatePrismSprite();

            // Apply rainbow gradient color based on index
            spriteRenderer.color = GetRainbowColor(index);
            spriteRenderer.sortingOrder = 50;

            // No collider or rigidbody - prism doesn't physically interact with anything
            // This allows players to pass through prisms freely

            // Add prism bullet detector component (uses Physics2D.OverlapCircleAll for bullet-only detection)
            var detector = prism.AddComponent<PrismBulletDetector>();
            detector.Initialize(this, ownerPlayer.playerID);

            return prism;
        }

        private Color GetRainbowColor(int index)
        {
            // 7 rainbow colors: Red, Orange, Yellow, Green, Blue, Indigo, Violet
            Color[] rainbowColors = new Color[]
            {
                new Color(1f, 0.3f, 0.3f, 0.7f),      // Red (lighter, transparent)
                new Color(1f, 0.65f, 0.3f, 0.7f),     // Orange
                new Color(1f, 1f, 0.3f, 0.7f),        // Yellow
                new Color(0.3f, 1f, 0.3f, 0.7f),      // Green
                new Color(0.3f, 0.6f, 1f, 0.7f),      // Blue
                new Color(0.5f, 0.3f, 0.9f, 0.7f),    // Indigo
                new Color(0.7f, 0.3f, 1f, 0.7f)       // Violet
            };

            // Cycle through rainbow colors
            return rainbowColors[index % rainbowColors.Length];
        }

        private Sprite CreatePrismSprite()
        {
            // Create a simple diamond/prism shape
            Texture2D texture = new Texture2D(32, 32);
            Color transparent = new Color(1, 1, 1, 0);
            Color prismColor = new Color(0.8f, 0.9f, 1f, 0.9f); // Light blue-white

            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    // Create diamond shape
                    float centerDist = Mathf.Abs(x - 16) + Mathf.Abs(y - 16);
                    if (centerDist < 12)
                    {
                        float alpha = 1f - (centerDist / 12f) * 0.3f;
                        texture.SetPixel(x, y, new Color(prismColor.r, prismColor.g, prismColor.b, alpha));
                    }
                    else
                    {
                        texture.SetPixel(x, y, transparent);
                    }
                }
            }
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32);
        }

        void Update()
        {
            if (ownerPlayer == null)
            {
                Destroy(gameObject);
                return;
            }

            // Handle charging sequence
            if (isCharging)
            {
                float chargeProgress = (Time.time - chargeStartTime) / chargeDuration;

                if (chargeProgress >= 1f)
                {
                    // Charge complete - fire beams
                    FireBeams();
                    // Note: isCharging is set to false in the coroutine after all beams finish
                }
                else
                {
                    // Move prisms to fan positions and apply charge effect
                    UpdateChargingPositions(chargeProgress);
                }
            }
            else if (isReturning)
            {
                // Handle return animation for each prism individually
                UpdateReturningPositions();
            }
            else
            {
                // Normal orbital rotation
                currentAngle += orbitSpeed * Time.deltaTime;
                if (currentAngle >= 360f) currentAngle -= 360f;

                // Calculate actual orbit radius based on player size
                float playerScale = 1f;
                if (characterData != null && characterData.stats != null)
                {
                    playerScale = characterData.stats.sizeMultiplier;
                }
                float actualRadius = baseOrbitRadius * playerScale;

                // Update prism positions
                for (int i = 0; i < prisms.Count; i++)
                {
                    if (prisms[i] != null)
                    {
                        float angle = currentAngle + (360f / prismCount) * i;
                        float radians = angle * Mathf.Deg2Rad;

                        Vector3 offset = new Vector3(
                            Mathf.Cos(radians) * actualRadius,
                            Mathf.Sin(radians) * actualRadius,
                            0f
                        );

                        prisms[i].transform.position = ownerPlayer.transform.position + offset;
                    }
                }
            }
        }

        /// <summary>
        /// Called when block is triggered - start charging
        /// </summary>
        private void OnBlockTriggered(BlockTrigger.BlockTriggerType trigger)
        {
            if (isCharging) return; // Already charging
            if (isReturning) return; // Still returning from previous activation

            // Check cooldown
            if (Time.time - lastActivationTime < cooldownTime)
            {
                return; // Still on cooldown
            }

            // Start charge sequence
            isCharging = true;
            chargeStartTime = Time.time;
            lastActivationTime = Time.time;
            fireDirection = GetAimDirection();

            // Calculate fan pattern positions (opposite to fire direction)
            CalculateFanPositions();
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

        private void SpawnRainbowBeam(Vector3 origin, Vector3 direction, Color beamColor)
        {
            GameObject beam = new GameObject("RainbowBeam");
            beam.transform.position = origin;
            // Normalize direction to prevent angle deviation
            Vector3 normalizedDirection = direction.normalized;
            beam.transform.right = normalizedDirection;
            beam.layer = 0;

            // Visual component - LineRenderer for colored beam
            var lineRenderer = beam.AddComponent<LineRenderer>();
            lineRenderer.startWidth = 0.3f;
            lineRenderer.endWidth = 0.1f;

            // Use gradient for beam effect with the prism's color
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));

            // Use the prism's color for the beam
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[]
                {
                    new GradientColorKey(beamColor, 0.0f),      // Start with prism color
                    new GradientColorKey(beamColor, 0.5f),      // Middle
                    new GradientColorKey(beamColor, 1.0f)       // End with same color
                },
                new GradientAlphaKey[]
                {
                    new GradientAlphaKey(1.0f, 0.0f),
                    new GradientAlphaKey(0.0f, 1.0f)
                }
            );
            lineRenderer.colorGradient = gradient;

            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, origin);
            lineRenderer.SetPosition(1, origin + normalizedDirection * 50f);
            lineRenderer.sortingOrder = 100;

            // No collider - beam is purely visual effect
            // Damage is handled by RainbowBeam's raycast system

            // Add beam behavior with burn effect - damage is 15% of target's max HP
            var beamScript = beam.AddComponent<RainbowBeam>();
            beamScript.Initialize(normalizedDirection, beamColor, 0f, beamDuration, beamSpeed, ownerPlayer.playerID, applyBurn: true, damagePercent: 0.15f);
        }

        private void CalculateFanPositions()
        {
            chargeTargetPositions.Clear();
            originalPositions.Clear();

            // Calculate opposite direction (behind player from fire direction)
            Vector3 oppositeDir = -fireDirection;

            // Create very tight fan pattern
            float fanAngle = 15f; // Further reduced from 30 to 15 degrees
            float angleStep = prismCount > 1 ? fanAngle / (prismCount - 1) : 0f;
            float startAngle = -fanAngle / 2f;

            // Calculate base angle from opposite direction
            float baseAngle = Mathf.Atan2(oppositeDir.y, oppositeDir.x) * Mathf.Rad2Deg;

            for (int i = 0; i < prisms.Count; i++)
            {
                if (prisms[i] != null)
                {
                    // Store original position
                    originalPositions.Add(prisms[i].transform.position);

                    // Calculate fan position
                    float fanAngleOffset = startAngle + angleStep * i;
                    float totalAngle = (baseAngle + fanAngleOffset) * Mathf.Deg2Rad;

                    Vector3 fanDir = new Vector3(Mathf.Cos(totalAngle), Mathf.Sin(totalAngle), 0f);
                    Vector3 targetPos = ownerPlayer.transform.position + fanDir * baseOrbitRadius * 1.2f; // Further reduced to 1.2x
                    chargeTargetPositions.Add(targetPos);
                }
            }
        }

        private void UpdateChargingPositions(float progress)
        {
            // Smooth interpolation
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

            for (int i = 0; i < prisms.Count; i++)
            {
                if (prisms[i] != null && i < originalPositions.Count && i < chargeTargetPositions.Count)
                {
                    // Move to fan position
                    prisms[i].transform.position = Vector3.Lerp(originalPositions[i], chargeTargetPositions[i], smoothProgress);

                    // Charging visual effect (pulsing and scaling)
                    var spriteRenderer = prisms[i].GetComponent<SpriteRenderer>();
                    if (spriteRenderer != null)
                    {
                        // Pulse effect
                        float pulse = 1f + Mathf.Sin(progress * Mathf.PI * 8f) * 0.3f * progress;
                        prisms[i].transform.localScale = Vector3.one * pulse;

                        // Increase brightness while maintaining rainbow color
                        Color baseColor = GetRainbowColor(i);
                        Color brightColor = new Color(baseColor.r * 2f, baseColor.g * 2f, baseColor.b * 2f, 1f);
                        spriteRenderer.color = Color.Lerp(baseColor, brightColor, progress);
                    }
                }
            }
        }

        private void UpdateReturningPositions()
        {
            bool allReturned = true;

            // Calculate actual orbit radius based on player size
            float playerScale = 1f;
            if (characterData != null && characterData.stats != null)
            {
                playerScale = characterData.stats.sizeMultiplier;
            }
            float actualRadius = baseOrbitRadius * playerScale;

            // Calculate return duration based on prism count
            float returnDuration = baseReturnDuration + (prismCount * 0.05f);

            for (int i = 0; i < prisms.Count; i++)
            {
                if (prisms[i] != null && i < prismReturnStartTimes.Count && i < chargeTargetPositions.Count)
                {
                    float returnProgress = (Time.time - prismReturnStartTimes[i]) / returnDuration;

                    if (returnProgress < 1f)
                    {
                        allReturned = false;

                        // Calculate target orbital position
                        float angle = currentAngle + (360f / prismCount) * i;
                        float radians = angle * Mathf.Deg2Rad;
                        Vector3 targetOrbitPos = ownerPlayer.transform.position + new Vector3(
                            Mathf.Cos(radians) * actualRadius,
                            Mathf.Sin(radians) * actualRadius,
                            0f
                        );

                        // Smooth interpolation from fan position to orbit
                        float smoothProgress = Mathf.SmoothStep(0f, 1f, returnProgress);
                        prisms[i].transform.position = Vector3.Lerp(chargeTargetPositions[i], targetOrbitPos, smoothProgress);
                    }
                    else
                    {
                        // Fully returned - just follow normal orbit
                        float angle = currentAngle + (360f / prismCount) * i;
                        float radians = angle * Mathf.Deg2Rad;
                        prisms[i].transform.position = ownerPlayer.transform.position + new Vector3(
                            Mathf.Cos(radians) * actualRadius,
                            Mathf.Sin(radians) * actualRadius,
                            0f
                        );
                    }
                }
            }

            // Continue rotating while returning
            currentAngle += orbitSpeed * Time.deltaTime;
            if (currentAngle >= 360f) currentAngle -= 360f;

            // If all prisms returned, exit returning state
            if (allReturned)
            {
                isReturning = false;
                prismReturnStartTimes.Clear();
            }
        }

        private void FireBeams()
        {
            // Start sequential firing coroutine
            StartCoroutine(FireBeamsSequentially());
        }

        private System.Collections.IEnumerator FireBeamsSequentially()
        {
            prismReturnStartTimes.Clear();

            // Fire from one end to the other with small delays
            for (int i = 0; i < prisms.Count; i++)
            {
                if (prisms[i] != null)
                {
                    // Reset visual effects to original rainbow color
                    var spriteRenderer = prisms[i].GetComponent<SpriteRenderer>();
                    if (spriteRenderer != null)
                    {
                        spriteRenderer.color = GetRainbowColor(i);
                    }
                    prisms[i].transform.localScale = Vector3.one;

                    // Spawn rainbow beam with matching color
                    Color beamColor = GetRainbowColor(i);
                    SpawnRainbowBeam(prisms[i].transform.position, fireDirection, beamColor);

                    // Calculate when this prism should start returning
                    // After beam duration completes + small delay for this specific prism
                    float returnDelay = 0.1f; // Small delay after beam ends
                    float returnStartTime = Time.time + beamDuration + returnDelay;
                    prismReturnStartTimes.Add(returnStartTime);
                }

                // Wait for a few ticks before firing next prism
                yield return new WaitForSeconds(0.05f); // 50ms delay between each prism
            }

            // Start return animation immediately after firing
            isCharging = false;
            isReturning = true;
        }

        void OnDestroy()
        {
            // Unsubscribe from block events
            if (ownerPlayer != null && ownerPlayer.data != null && ownerPlayer.data.block != null)
            {
                ownerPlayer.data.block.BlockAction -= OnBlockTriggered;
            }

            // Clean up prisms
            foreach (var prism in prisms)
            {
                if (prism != null)
                {
                    Destroy(prism);
                }
            }
            prisms.Clear();
        }
    }
}
