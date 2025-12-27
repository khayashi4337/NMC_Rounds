using HarmonyLib;
using UnityEngine;

namespace NiriMagicClasses.Patches
{
    /// <summary>
    /// Patch ProjectileHit.Hit to apply burn/wet effects when bullets hit players
    /// </summary>
    [HarmonyPatch(typeof(ProjectileHit), "Hit")]
    class ProjectileHitPatch
    {
        static void Postfix(ProjectileHit __instance, HitInfo hit, bool forceCall)
        {
            try
            {
                if (__instance == null || hit == null || hit.transform == null)
                {
                    return;
                }

            // Find the player that was HIT
            Player hitPlayer = hit.transform.GetComponent<Player>();
            if (hitPlayer == null)
            {
                hitPlayer = hit.transform.GetComponentInParent<Player>();
            }
            if (hitPlayer == null)
            {
                return;
            }

            // Find the player who OWNS this bullet
            Player ownerPlayer = __instance.ownPlayer;
            if (ownerPlayer == null)
            {
                return;
            }

            // Don't apply to self
            if (hitPlayer.playerID == ownerPlayer.playerID)
            {
                return;
            }

            // Check if owner has burn attack
            var burnData = ownerPlayer.GetComponent<Effects.BurnAttackData>();
            if (burnData != null && burnData.isActive)
            {
                var existing = hitPlayer.GetComponent<Effects.BurnEffect>();
                if (existing != null)
                {
                    existing.ExtendDuration(burnData.duration);
                }
                else
                {
                    var burn = hitPlayer.gameObject.AddComponent<Effects.BurnEffect>();
                    burn.Initialize(hitPlayer, burnData.duration);
                }
            }

            // Check if owner has wet attack
            var wetData = ownerPlayer.GetComponent<Effects.WetAttackData>();
            if (wetData != null && wetData.isActive)
            {
                var existing = hitPlayer.GetComponent<Effects.WetEffect>();
                if (existing != null)
                {
                    existing.ExtendDuration(wetData.duration);
                }
                else
                {
                    var wet = hitPlayer.gameObject.AddComponent<Effects.WetEffect>();
                    wet.Initialize(hitPlayer, wetData.duration);
                }
            }

            // Check if owner has freeze attack
            var freezeData = ownerPlayer.GetComponent<Effects.FreezeAttackData>();
            if (freezeData != null && freezeData.isActive)
            {
                var existing = hitPlayer.GetComponent<Effects.FreezeEffect>();
                if (existing != null)
                {
                    existing.ExtendDuration(freezeData.duration);
                }
                else
                {
                    var freeze = hitPlayer.gameObject.AddComponent<Effects.FreezeEffect>();
                    freeze.Initialize(hitPlayer, freezeData.duration);
                }
            }

            // Deep Ocean applies effects via BubbleBullet component, not on hit
            // No need to check for DeepOceanAttackData here

            // Check if owner has vibration attack - spawn lightning on hit
            var vibrationData = ownerPlayer.GetComponent<Effects.VibrationAttackData>();
            if (vibrationData != null && vibrationData.isActive)
            {
                // Spawn lightning strike at hit position
                GameObject lightningObj = new GameObject("LightningStrike");
                lightningObj.transform.position = hit.point;

                var lightning = lightningObj.AddComponent<Effects.LightningStrike>();
                float lightningDamage = __instance.damage * vibrationData.lightningDamageMultiplier;
                lightning.Initialize(hit.point, lightningDamage, ownerPlayer.playerID);
            }

            // Check if owner has earth attack - spawn stone obstacle on ANY hit
            var earthData = ownerPlayer.GetComponent<Effects.EarthAttackData>();
            if (earthData != null && earthData.isActive)
            {
                // Spawn stone obstacle at hit position
                GameObject obstacleObj = new GameObject("StoneObstacle");
                obstacleObj.transform.position = hit.point;
                obstacleObj.layer = 0; // Default layer for collision

                var obstacle = obstacleObj.AddComponent<Effects.StoneObstacle>();
                obstacle.Initialize(hit.point, earthData.obstacleRadius, earthData.obstacleDuration);
            }
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogError($"[NMC] ProjectileHit patch error: {e.Message}");
            }
        }
    }
}
