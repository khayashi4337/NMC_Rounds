using UnityEngine;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Gravity Inversion System - Inverts gravity for player and their bullets
    /// Activated by pressing W key
    /// </summary>
    public class GravityInversionSystem : MonoBehaviour
    {
        private Player ownerPlayer;
        private bool isInverted = false;

        private float normalGravityScale = 1f;
        private float maxFallSpeed = 8f; // Maximum fall speed cap for both normal and inverted gravity
        private float lastLogTime = 0f;
        private bool isInitialized = false;

        void Start()
        {
            ownerPlayer = GetComponent<Player>();
            if (ownerPlayer == null)
            {
                Destroy(this);
                return;
            }

            TryInitialize();
        }

        void TryInitialize()
        {
            if (isInitialized || ownerPlayer == null) return;

            // Store original gravity scale (delayed init if data not ready)
            if (ownerPlayer.data != null && ownerPlayer.data.playerVel != null)
            {
                var gravity = ownerPlayer.data.playerVel.GetComponent<Gravity>();
                if (gravity != null)
                {
                    normalGravityScale = gravity.gravityForce;
                    isInitialized = true;
                    Debug.Log($"[NMC] GravityInversionSystem initialized for Player {ownerPlayer.playerID}, normalGravity: {normalGravityScale}, maxFallSpeed: {maxFallSpeed}");
                }
            }
        }

        void Update()
        {
            if (ownerPlayer == null || ownerPlayer.data == null) return;

            // Try to initialize if not yet done
            TryInitialize();

            // Check for W key press (toggle gravity)
            bool wKeyPressed = false;
            try
            {
                wKeyPressed = Input.GetKeyDown(KeyCode.W);
            }
            catch (System.Exception)
            {
                // Input not available
                return;
            }

            if (wKeyPressed)
            {
                // Toggle gravity inversion
                isInverted = !isInverted;
                ApplyGravityInversion();

                Debug.Log($"[NMC] Player {ownerPlayer.playerID} gravity inverted: {isInverted}");
            }
        }

        void FixedUpdate()
        {
            if (ownerPlayer == null) return;

            // Try to initialize if not yet done
            TryInitialize();

            // Apply maximum fall speed cap in FixedUpdate (physics update)
            var rigidbody = ownerPlayer.GetComponent<Rigidbody2D>();
            if (rigidbody != null)
            {
                Vector2 velocity = rigidbody.velocity;

                // Clamp vertical velocity to maximum fall speed (both normal and inverted directions)
                if (Mathf.Abs(velocity.y) > maxFallSpeed)
                {
                    float originalY = velocity.y;
                    velocity.y = Mathf.Sign(velocity.y) * maxFallSpeed;
                    rigidbody.velocity = velocity;

                    // Debug log every 2 seconds when clamping occurs
                    if (Time.time - lastLogTime > 2f)
                    {
                        Debug.Log($"[NMC] Player {ownerPlayer.playerID} fall speed clamped: {originalY:F2} -> {velocity.y:F2} (max: {maxFallSpeed})");
                        lastLogTime = Time.time;
                    }
                }
            }
        }

        private void ApplyGravityInversion()
        {
            if (ownerPlayer == null || ownerPlayer.data == null || ownerPlayer.data.playerVel == null) return;

            // Apply gravity inversion - only change gravity acceleration direction
            var gravity = ownerPlayer.data.playerVel.GetComponent<Gravity>();
            if (gravity != null)
            {
                if (isInverted)
                {
                    // Inverted gravity (negative direction, pulls upward)
                    gravity.gravityForce = -Mathf.Abs(normalGravityScale);
                }
                else
                {
                    // Normal gravity (positive direction, pulls downward)
                    gravity.gravityForce = Mathf.Abs(normalGravityScale);
                }
            }

            // Note: Bullet gravity inversion is handled in ProjectileInit_Patch
        }

        public bool IsInverted()
        {
            return isInverted;
        }

        void OnDestroy()
        {
            // Reset gravity to normal
            if (ownerPlayer != null && ownerPlayer.data != null && ownerPlayer.data.playerVel != null)
            {
                var gravity = ownerPlayer.data.playerVel.GetComponent<Gravity>();
                if (gravity != null)
                {
                    gravity.gravityForce = normalGravityScale;
                }
            }
        }
    }
}
