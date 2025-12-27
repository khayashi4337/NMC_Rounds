using UnityEngine;

namespace NiriMagicClasses.Utils
{
    /// <summary>
    /// Utility to change bullet colors
    /// </summary>
    public static class BulletColorChanger
    {
        public static void SetBulletColor(Gun gun, Color color)
        {
            // This will be applied when the bullet is spawned
            // We need to use a MonoBehaviour that changes the color on spawn
            var colorEffect = gun.GetComponentInChildren<BulletColorEffect>();
            if (colorEffect == null)
            {
                colorEffect = gun.gameObject.AddComponent<BulletColorEffect>();
                // Force immediate hook setup since Start() might not be called yet
                colorEffect.ForceHook();
            }
            colorEffect.bulletColor = color;
        }
    }

    public class BulletColorEffect : MonoBehaviour
    {
        public Color bulletColor = Color.white;
        private Gun gun;
        private bool isHooked = false;

        void Start()
        {
            // Hook into bullet spawn when component starts
            HookGun();
        }

        void OnEnable()
        {
            // Also hook when enabled (in case Start already happened)
            HookGun();
        }

        public void ForceHook()
        {
            HookGun();
        }

        private void HookGun()
        {
            if (isHooked) return;

            gun = GetComponent<Gun>();
            if (gun != null)
            {
                gun.ShootPojectileAction += OnShootProjectile;
                isHooked = true;
            }
        }

        void OnDisable()
        {
            // Unhook when disabled to prevent memory leaks
            if (gun != null && isHooked)
            {
                gun.ShootPojectileAction -= OnShootProjectile;
                isHooked = false;
            }
        }

        private void OnShootProjectile(GameObject bullet)
        {
            if (bullet != null)
            {
                var spriteRenderers = bullet.GetComponentsInChildren<SpriteRenderer>();
                foreach (var sr in spriteRenderers)
                {
                    sr.color = bulletColor;
                }

                var trailRenderers = bullet.GetComponentsInChildren<TrailRenderer>();
                foreach (var tr in trailRenderers)
                {
                    tr.startColor = bulletColor;
                    tr.endColor = new Color(bulletColor.r, bulletColor.g, bulletColor.b, 0f);
                }

                var lineRenderers = bullet.GetComponentsInChildren<LineRenderer>();
                foreach (var lr in lineRenderers)
                {
                    lr.startColor = bulletColor;
                    lr.endColor = bulletColor;
                }
            }
        }
    }
}
