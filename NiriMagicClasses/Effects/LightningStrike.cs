using UnityEngine;
using System.Collections.Generic;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Lightning strike effect spawned at bullet impact
    /// </summary>
    public class LightningStrike : MonoBehaviour
    {
        private float damage;
        private int ownerPlayerID;
        private float lifetime = 0.3f;
        private float timer = 0f;
        private LineRenderer[] lightningBolts;
        private HashSet<int> hitPlayers = new HashSet<int>();

        public void Initialize(Vector3 strikePosition, float strikeDamage, int playerID)
        {
            damage = strikeDamage;
            ownerPlayerID = playerID;
            transform.position = strikePosition;

            CreateLightningVisual();
            CreateDamageArea();
        }

        private void CreateLightningVisual()
        {
            // Create 3 lightning bolts from sky
            lightningBolts = new LineRenderer[3];

            for (int i = 0; i < 3; i++)
            {
                GameObject boltObj = new GameObject($"LightningBolt_{i}");
                boltObj.transform.SetParent(transform);
                boltObj.transform.localPosition = Vector3.zero;

                LineRenderer lr = boltObj.AddComponent<LineRenderer>();
                lr.startWidth = 0.2f;
                lr.endWidth = 0.1f;
                lr.material = new Material(Shader.Find("Sprites/Default"));
                lr.startColor = new Color(1f, 1f, 0.5f, 1f); // Bright yellow
                lr.endColor = new Color(0.5f, 0.5f, 1f, 1f); // Electric blue
                lr.sortingOrder = 150;

                // Create jagged lightning path from above
                int segments = 8;
                lr.positionCount = segments;

                Vector3 startPos = transform.position + Vector3.up * 10f + new Vector3(Random.Range(-1f, 1f), 0, 0);
                Vector3 endPos = transform.position;

                for (int j = 0; j < segments; j++)
                {
                    float t = j / (float)(segments - 1);
                    Vector3 pos = Vector3.Lerp(startPos, endPos, t);

                    // Add randomness for jagged effect
                    if (j > 0 && j < segments - 1)
                    {
                        pos.x += Random.Range(-0.3f, 0.3f);
                    }

                    lr.SetPosition(j, pos);
                }

                lightningBolts[i] = lr;
            }
        }

        private void CreateDamageArea()
        {
            // Create trigger area for damage
            GameObject damageArea = new GameObject("LightningDamageArea");
            damageArea.transform.SetParent(transform);
            damageArea.transform.localPosition = Vector3.zero;

            CircleCollider2D collider = damageArea.AddComponent<CircleCollider2D>();
            collider.radius = 1.5f; // Lightning strike radius
            collider.isTrigger = true;

            LightningDamageArea damageScript = damageArea.AddComponent<LightningDamageArea>();
            damageScript.Initialize(damage, ownerPlayerID);
        }

        void Update()
        {
            timer += Time.deltaTime;

            // Fade out lightning
            if (lightningBolts != null)
            {
                float alpha = 1f - (timer / lifetime);
                foreach (var bolt in lightningBolts)
                {
                    if (bolt != null)
                    {
                        bolt.startColor = new Color(1f, 1f, 0.5f, alpha);
                        bolt.endColor = new Color(0.5f, 0.5f, 1f, alpha * 0.5f);
                    }
                }
            }

            if (timer >= lifetime)
            {
                Destroy(gameObject);
            }
        }
    }

    /// <summary>
    /// Damage area component for lightning strike
    /// </summary>
    public class LightningDamageArea : MonoBehaviour
    {
        private float damage;
        private int ownerPlayerID;
        private HashSet<int> hitPlayers = new HashSet<int>();

        public void Initialize(float dmg, int playerID)
        {
            damage = dmg;
            ownerPlayerID = playerID;
        }

        void Start()
        {
            // Deal damage immediately to all players in area
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 1.5f);

            foreach (var col in colliders)
            {
                if (col == null) continue;

                Player player = col.GetComponent<Player>();
                if (player == null)
                {
                    player = col.GetComponentInParent<Player>();
                }

                if (player != null && player.playerID != ownerPlayerID && !hitPlayers.Contains(player.playerID))
                {
                    hitPlayers.Add(player.playerID);

                    var healthHandler = player.data.healthHandler;
                    if (healthHandler != null)
                    {
                        healthHandler.CallTakeDamage(
                            new Vector2(damage, 0f),
                            transform.position,
                            null,
                            null,
                            true
                        );
                    }
                }
            }
        }
    }
}
