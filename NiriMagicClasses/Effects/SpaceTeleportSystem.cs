using UnityEngine;
using System.Collections.Generic;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Space teleport system - swap all objects between two circles
    /// Uses Block button to activate teleport
    /// </summary>
    public class SpaceTeleportSystem : MonoBehaviour
    {
        private Player ownerPlayer;
        private GameObject originCircle;
        private GameObject destinationCircle;
        private SpriteRenderer originRenderer;
        private SpriteRenderer destinationRenderer;

        private bool isOriginFixed = false;
        private Vector3 fixedOriginPosition;
        private float circleRadius = 3.5f; // Same as prism orbital radius

        public float cooldownTime = 15f;
        private float currentCooldown = 0f;
        private bool isOnCooldown = false;

        private bool wasBlockHeldLastFrame = false;

        void Start()
        {
            try
            {
                ownerPlayer = GetComponent<Player>();
                if (ownerPlayer == null)
                {
                    Destroy(this);
                    return;
                }

                CreateCircles();
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogError($"[NMC] SpaceTeleportSystem Start error: {e.Message}");
                Destroy(this);
            }
        }

        private void CreateCircles()
        {
            // Create origin circle
            originCircle = new GameObject("SpaceTeleport_Origin");
            originRenderer = originCircle.AddComponent<SpriteRenderer>();
            originRenderer.sprite = CreateCircleSprite();
            originRenderer.color = new Color(0.3f, 0.8f, 1f, 0.4f); // Cyan/light blue translucent
            originRenderer.sortingOrder = 50;

            // Create destination circle (initially hidden)
            destinationCircle = new GameObject("SpaceTeleport_Destination");
            destinationRenderer = destinationCircle.AddComponent<SpriteRenderer>();
            destinationRenderer.sprite = CreateCircleSprite();
            destinationRenderer.color = new Color(1f, 0.5f, 1f, 0.4f); // Purple translucent
            destinationRenderer.sortingOrder = 50;
            destinationCircle.SetActive(false);
        }

        private Sprite CreateCircleSprite()
        {
            int size = 256;
            Texture2D texture = new Texture2D(size, size);
            Vector2 center = new Vector2(size / 2f, size / 2f);
            float radius = size / 2f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);

                    if (distance < radius && distance > radius - 10f)
                    {
                        // Draw circle outline
                        float alpha = 0.8f;
                        texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                    }
                    else if (distance < radius)
                    {
                        // Fill with faint color
                        texture.SetPixel(x, y, new Color(1f, 1f, 1f, 0.1f));
                    }
                    else
                    {
                        texture.SetPixel(x, y, Color.clear);
                    }
                }
            }

            texture.Apply();

            return Sprite.Create(
                texture,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                size / (circleRadius * 2f)
            );
        }

        void Update()
        {
            if (ownerPlayer == null || ownerPlayer.data == null) return;

            // Handle cooldown
            if (isOnCooldown)
            {
                currentCooldown -= Time.deltaTime;
                if (currentCooldown <= 0f)
                {
                    isOnCooldown = false;
                    isOriginFixed = false;
                    if (originCircle != null) originCircle.SetActive(true);
                    if (destinationCircle != null) destinationCircle.SetActive(false);
                }
                else
                {
                    // Hide circles during cooldown
                    if (originCircle != null) originCircle.SetActive(false);
                    if (destinationCircle != null) destinationCircle.SetActive(false);
                    return;
                }
            }

            // Get aim direction from THIS player's gun
            Vector3 aimPosition = GetAimPosition();

            // Use THIS player's block button for input
            bool blockHeld = false;
            bool blockPressed = false;
            bool blockReleased = false;

            try
            {
                var block = ownerPlayer.data.block;
                if (block != null)
                {
                    blockHeld = block.IsBlocking();
                    blockPressed = blockHeld && !wasBlockHeldLastFrame;
                    blockReleased = !blockHeld && wasBlockHeldLastFrame;
                    wasBlockHeldLastFrame = blockHeld;
                }
            }
            catch (System.Exception)
            {
                // Block not available, skip this frame
                return;
            }

            if (!isOriginFixed)
            {
                // Origin circle follows aim direction
                if (originCircle != null)
                {
                    originCircle.transform.position = aimPosition;
                }

                if (blockPressed)
                {
                    // Fix origin position
                    isOriginFixed = true;
                    fixedOriginPosition = aimPosition;
                    if (destinationCircle != null)
                    {
                        destinationCircle.SetActive(true);
                    }
                }
            }
            else
            {
                // Origin is fixed, destination follows aim direction
                if (originCircle != null)
                {
                    originCircle.transform.position = fixedOriginPosition;
                }

                if (destinationCircle != null && blockHeld)
                {
                    destinationCircle.transform.position = aimPosition;
                }

                if (blockReleased)
                {
                    // Execute teleport
                    ExecuteTeleport(fixedOriginPosition, aimPosition);

                    // Start cooldown
                    isOnCooldown = true;
                    currentCooldown = cooldownTime;
                }
            }

            // Pulsing animation
            float pulse = 0.3f + Mathf.Sin(Time.time * 3f) * 0.1f;
            if (originRenderer != null && originCircle.activeSelf)
            {
                originRenderer.color = new Color(0.3f, 0.8f, 1f, pulse); // Cyan
            }
            if (destinationRenderer != null && destinationCircle.activeSelf)
            {
                destinationRenderer.color = new Color(1f, 0.5f, 1f, pulse);
            }
        }

        private Vector3 GetAimPosition()
        {
            try
            {
                if (ownerPlayer == null) return Vector3.zero;

                // Get mouse position in world space
                Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                mousePosition.z = 0f;

                // Calculate direction from player to mouse cursor
                Vector3 playerPosition = ownerPlayer.transform.position;
                Vector3 direction = (mousePosition - playerPosition).normalized;

                // Place destination at fixed distance from player in cursor direction
                float targetDistance = 5f;
                return playerPosition + direction * targetDistance;
            }
            catch (System.Exception)
            {
                // Input not available
            }

            return ownerPlayer != null ? ownerPlayer.transform.position : Vector3.zero;
        }

        private void ExecuteTeleport(Vector3 origin, Vector3 destination)
        {
            // Find all objects in origin circle
            Collider2D[] originObjects = Physics2D.OverlapCircleAll(origin, circleRadius);
            List<GameObject> originList = new List<GameObject>();

            foreach (var col in originObjects)
            {
                if (col != null && col.gameObject != null)
                {
                    GameObject rootObj = null;

                    // Check for player first (highest priority)
                    var player = col.GetComponent<Player>();
                    if (player != null)
                    {
                        rootObj = player.gameObject;
                    }
                    // Check for projectile
                    else if (col.GetComponent<ProjectileHit>() != null)
                    {
                        rootObj = col.attachedRigidbody != null ?
                            col.attachedRigidbody.gameObject : col.gameObject;
                    }
                    // Check for other physics objects
                    else if (col.attachedRigidbody != null)
                    {
                        rootObj = col.attachedRigidbody.gameObject;
                    }

                    if (rootObj != null && !originList.Contains(rootObj))
                    {
                        originList.Add(rootObj);
                    }
                }
            }

            // Find all objects in destination circle
            Collider2D[] destinationObjects = Physics2D.OverlapCircleAll(destination, circleRadius);
            List<GameObject> destinationList = new List<GameObject>();

            foreach (var col in destinationObjects)
            {
                if (col != null && col.gameObject != null)
                {
                    GameObject rootObj = null;

                    // Check for player first (highest priority)
                    var player = col.GetComponent<Player>();
                    if (player != null)
                    {
                        rootObj = player.gameObject;
                    }
                    // Check for projectile
                    else if (col.GetComponent<ProjectileHit>() != null)
                    {
                        rootObj = col.attachedRigidbody != null ?
                            col.attachedRigidbody.gameObject : col.gameObject;
                    }
                    // Check for other physics objects
                    else if (col.attachedRigidbody != null)
                    {
                        rootObj = col.attachedRigidbody.gameObject;
                    }

                    if (rootObj != null && !destinationList.Contains(rootObj))
                    {
                        destinationList.Add(rootObj);
                    }
                }
            }

            // Swap positions
            Vector3 offset = destination - origin;

            // Teleport origin objects to destination
            foreach (var obj in originList)
            {
                if (obj != null && !destinationList.Contains(obj))
                {
                    obj.transform.position += offset;
                }
            }

            // Teleport destination objects to origin
            foreach (var obj in destinationList)
            {
                if (obj != null && !originList.Contains(obj))
                {
                    obj.transform.position -= offset;
                }
            }

            // Objects in both circles swap
            // (they will be handled by the above logic correctly)
        }

        void OnDestroy()
        {
            if (originCircle != null)
            {
                Destroy(originCircle);
            }
            if (destinationCircle != null)
            {
                Destroy(destinationCircle);
            }
        }
    }
}
