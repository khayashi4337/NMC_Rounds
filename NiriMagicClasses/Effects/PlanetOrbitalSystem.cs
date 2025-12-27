using UnityEngine;
using System.Collections.Generic;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Planet Orbital System - Creates orbiting satellites that damage enemies
    /// Three satellites with different orbital radii
    /// </summary>
    public class PlanetOrbitalSystem : MonoBehaviour
    {
        private Player ownerPlayer;
        private List<GameObject> satellites = new List<GameObject>();
        private List<GameObject> asteroids = new List<GameObject>();

        public int satelliteCount = 3;
        public float baseOrbitRadius = 3.75f; // Increased from 3.0 to 3.75 (1.25x)
        public float orbitSpeed = 120f; // degrees per second
        public float satelliteDamage = 5f;
        public bool hasAsteroidBelt = false;

        void Start()
        {
            ownerPlayer = GetComponent<Player>();
            if (ownerPlayer == null)
            {
                Destroy(this);
                return;
            }

            CreateSatellites();
        }

        private void CreateSatellites()
        {
            // Create satellites with variable parameters based on distance
            // Closer satellites: smaller size, faster speed, smaller radius
            // Farther satellites: larger size, slower speed, larger radius

            // Calculate scaling range based on satellite count
            // More satellites = wider range of orbit radii
            float minScale = 0.7f; // Minimum orbit scale (constant)
            float maxScaleRange = 1.0f + (satelliteCount - 1) * 0.8f; // Increases with satellite count (increased from 0.5 to 0.8)
            // For 3 satellites: 1.0 + 2*0.8 = 2.6
            // For 5 satellites: 1.0 + 4*0.8 = 4.2
            // For 10 satellites: 1.0 + 9*0.8 = 8.2

            for (int i = 0; i < satelliteCount; i++)
            {
                float distanceFactor = (float)i / Mathf.Max(1f, satelliteCount - 1); // 0.0 to 1.0

                // Orbit radius: power function (x^1.2) with scaling based on satellite count
                float powerScale = Mathf.Pow(distanceFactor, 1.2f);
                float orbitRadius = baseOrbitRadius * (minScale + powerScale * maxScaleRange);

                // Satellite size: smaller for close, larger for far
                float satelliteSize = 0.6f + distanceFactor * 0.8f; // 0.6 to 1.4

                // Orbit speed multiplier: inner fast, outer very slow (exponential falloff)
                // Using power function to make outer planets much slower
                // Add minimum constant so outermost planet still moves
                float speedMultiplier = 0.2f + 1.8f * Mathf.Pow(1f - distanceFactor, 1.5f); // 2.0x to 0.2x

                float angleOffset = (360f / satelliteCount) * i;
                GameObject satellite = CreateSatellite(orbitRadius, angleOffset, i, satelliteSize, speedMultiplier);
                satellites.Add(satellite);
            }

            // Create asteroid belt if enabled (between 4th and 5th planets)
            if (hasAsteroidBelt && satelliteCount >= 5)
            {
                CreateAsteroidBelt();
            }
        }

        private void CreateAsteroidBelt()
        {
            // Calculate orbit radii for 4th and 5th planets
            float dist4 = 3f / Mathf.Max(1f, satelliteCount - 1);
            float dist5 = 4f / Mathf.Max(1f, satelliteCount - 1);

            float minScale = 0.7f;
            float maxScaleRange = 1.0f + (satelliteCount - 1) * 0.8f; // Match main satellite calculation

            float powerScale4 = Mathf.Pow(dist4, 1.2f);
            float radius4 = baseOrbitRadius * (minScale + powerScale4 * maxScaleRange);

            float powerScale5 = Mathf.Pow(dist5, 1.2f);
            float radius5 = baseOrbitRadius * (minScale + powerScale5 * maxScaleRange);

            // Create 11 small asteroids with random radii and speeds between 4th and 5th planets
            for (int i = 0; i < 11; i++)
            {
                float randomRadius = Random.Range(radius4, radius5);
                float randomAngle = Random.Range(0f, 360f);
                float randomSize = Random.Range(0.15f, 0.3f); // Very small
                float randomSpeed = Random.Range(0.5f, 2.0f); // Variable speed (reduced max from 3.0 to 2.0)

                GameObject asteroid = CreateSatellite(randomRadius, randomAngle, 100 + i, randomSize, randomSpeed);
                asteroids.Add(asteroid);
            }
        }

        private GameObject CreateSatellite(float orbitRadius, float angleOffset, int index, float satelliteSize, float speedMultiplier)
        {
            GameObject satellite = new GameObject($"Satellite_{index}");
            satellite.layer = 0;

            // Add visual
            var spriteRenderer = satellite.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = CreateSatelliteSprite();
            spriteRenderer.color = new Color(0.6f, 0.6f, 0.8f, 0.9f); // Blueish gray
            spriteRenderer.sortingOrder = 50;

            // Set size based on distance (variable size)
            satellite.transform.localScale = Vector3.one * satelliteSize;

            // Add collider for damage (scale collider radius with satellite size)
            var collider = satellite.AddComponent<CircleCollider2D>();
            collider.radius = 0.5f * satelliteSize;
            collider.isTrigger = true;

            // Add damage component with speed multiplier
            var damageScript = satellite.AddComponent<SatelliteDamage>();
            damageScript.Initialize(ownerPlayer.playerID, satelliteDamage, orbitRadius, angleOffset, speedMultiplier);

            return satellite;
        }

        private Sprite CreateSatelliteSprite()
        {
            int size = 32;
            Texture2D texture = new Texture2D(size, size);
            Vector2 center = new Vector2(size / 2f, size / 2f);
            float radius = size / 2f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);

                    if (distance < radius)
                    {
                        // Gradient from center to edge
                        float gradient = 1f - (distance / radius);
                        float brightness = 0.5f + gradient * 0.5f;
                        texture.SetPixel(x, y, new Color(brightness, brightness, brightness + 0.2f, 0.9f));
                    }
                    else
                    {
                        texture.SetPixel(x, y, Color.clear);
                    }
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32);
        }

        void Update()
        {
            if (ownerPlayer == null)
            {
                Destroy(gameObject);
                return;
            }

            // Update satellite positions with individual speeds
            for (int i = 0; i < satellites.Count; i++)
            {
                if (satellites[i] != null)
                {
                    var damageScript = satellites[i].GetComponent<SatelliteDamage>();
                    if (damageScript != null)
                    {
                        // Update each satellite's individual angle based on its speed multiplier
                        damageScript.currentAngle += orbitSpeed * damageScript.speedMultiplier * Time.deltaTime;
                        if (damageScript.currentAngle >= 360f) damageScript.currentAngle -= 360f;

                        float angle = damageScript.currentAngle;
                        float radians = angle * Mathf.Deg2Rad;

                        Vector3 offset = new Vector3(
                            Mathf.Cos(radians) * damageScript.orbitRadius,
                            Mathf.Sin(radians) * damageScript.orbitRadius,
                            0f
                        );

                        satellites[i].transform.position = ownerPlayer.transform.position + offset;
                    }
                }
            }

            // Update asteroid positions with individual speeds
            for (int i = 0; i < asteroids.Count; i++)
            {
                if (asteroids[i] != null)
                {
                    var damageScript = asteroids[i].GetComponent<SatelliteDamage>();
                    if (damageScript != null)
                    {
                        // Update each asteroid's individual angle based on its speed multiplier
                        damageScript.currentAngle += orbitSpeed * damageScript.speedMultiplier * Time.deltaTime;
                        if (damageScript.currentAngle >= 360f) damageScript.currentAngle -= 360f;

                        float angle = damageScript.currentAngle;
                        float radians = angle * Mathf.Deg2Rad;

                        Vector3 offset = new Vector3(
                            Mathf.Cos(radians) * damageScript.orbitRadius,
                            Mathf.Sin(radians) * damageScript.orbitRadius,
                            0f
                        );

                        asteroids[i].transform.position = ownerPlayer.transform.position + offset;
                    }
                }
            }
        }

        public void RebuildSatellites()
        {
            // Destroy existing satellites
            foreach (var satellite in satellites)
            {
                if (satellite != null)
                {
                    Destroy(satellite);
                }
            }
            satellites.Clear();

            // Destroy existing asteroids
            foreach (var asteroid in asteroids)
            {
                if (asteroid != null)
                {
                    Destroy(asteroid);
                }
            }
            asteroids.Clear();

            // Create new satellites with updated count
            CreateSatellites();
        }

        void OnDestroy()
        {
            // Clean up satellites
            foreach (var satellite in satellites)
            {
                if (satellite != null)
                {
                    Destroy(satellite);
                }
            }
            satellites.Clear();

            // Clean up asteroids
            foreach (var asteroid in asteroids)
            {
                if (asteroid != null)
                {
                    Destroy(asteroid);
                }
            }
            asteroids.Clear();
        }
    }

    /// <summary>
    /// Satellite damage component - deals damage to enemies on contact
    /// </summary>
    public class SatelliteDamage : MonoBehaviour
    {
        public int ownerPlayerID;
        public float damage;
        public float orbitRadius;
        public float speedMultiplier;
        public float currentAngle;
        private HashSet<int> hitPlayersThisFrame = new HashSet<int>();
        private float damageInterval = 0.5f; // Deal damage every 0.5 seconds
        private float lastDamageTime = 0f;

        public void Initialize(int playerID, float dmg, float radius, float angleOffset, float speedMult)
        {
            ownerPlayerID = playerID;
            damage = dmg;
            orbitRadius = radius;
            currentAngle = angleOffset; // Start at offset angle
            speedMultiplier = speedMult;
        }

        void OnTriggerStay2D(Collider2D collision)
        {
            if (Time.time - lastDamageTime < damageInterval) return;

            Player hitPlayer = collision.GetComponent<Player>();
            if (hitPlayer == null)
            {
                hitPlayer = collision.GetComponentInParent<Player>();
            }

            if (hitPlayer != null && hitPlayer.playerID != ownerPlayerID)
            {
                if (!hitPlayersThisFrame.Contains(hitPlayer.playerID))
                {
                    var healthHandler = hitPlayer.data.healthHandler;
                    if (healthHandler != null)
                    {
                        healthHandler.CallTakeDamage(
                            new Vector2(damage, 0f),
                            transform.position,
                            null,
                            null,
                            true
                        );
                        hitPlayersThisFrame.Add(hitPlayer.playerID);
                    }
                }
            }
        }

        void LateUpdate()
        {
            // Clear hit tracking for next damage interval
            if (Time.time - lastDamageTime >= damageInterval)
            {
                hitPlayersThisFrame.Clear();
                lastDamageTime = Time.time;
            }
        }
    }
}
