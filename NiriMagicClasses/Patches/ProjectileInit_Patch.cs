using HarmonyLib;
using UnityEngine;

namespace NiriMagicClasses.Patches
{
    /// <summary>
    /// Patch ProjectileInit to add aura to vibration bullets
    /// </summary>
    [HarmonyPatch(typeof(ProjectileInit))]
    class ProjectileInit_Patch
    {
        [HarmonyPatch("Start")]
        [HarmonyPostfix]
        static void Start_Postfix(ProjectileInit __instance)
        {
            try
            {
                // Check if bullet owner has vibration
                var projectile = __instance.GetComponent<ProjectileHit>();
                if (projectile == null || projectile.ownPlayer == null)
                {
                    return;
                }

                var vibrationData = projectile.ownPlayer.GetComponent<Effects.VibrationAttackData>();
                if (vibrationData != null && vibrationData.isActive)
                {
                    // Add vibration aura to bullet (lightning handled in ProjectileHitPatch)
                    var aura = __instance.gameObject.AddComponent<Effects.VibrationBulletAura>();
                }

                // Check if bullet owner has gravity inversion
                var gravitySystem = projectile.ownPlayer.GetComponent<Effects.GravityInversionSystem>();
                if (gravitySystem != null && gravitySystem.IsInverted())
                {
                    // Invert bullet gravity
                    var bulletGravity = __instance.GetComponent<Gravity>();
                    if (bulletGravity != null)
                    {
                        bulletGravity.gravityForce *= -1f;
                    }
                }
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogError($"[NMC] ProjectileInit patch error: {e.Message}");
            }
        }
    }
}
