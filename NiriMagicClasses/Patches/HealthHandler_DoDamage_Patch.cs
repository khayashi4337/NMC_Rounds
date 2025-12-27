using HarmonyLib;
using UnityEngine;

namespace NiriMagicClasses.Patches
{
    /// <summary>
    /// Patch HealthHandler.DoDamage to apply effects when players take damage from bullets
    /// </summary>
    [HarmonyPatch(typeof(HealthHandler), "DoDamage")]
    class HealthHandler_DoDamage_Patch
    {
        static void Postfix(HealthHandler __instance, Vector2 damage, Vector2 position, Color blinkColor, GameObject damagingWeapon, Player damagingPlayer)
        {
            try
            {
                // If damage was caused by another player's weapon
                if (damagingPlayer == null || damagingWeapon == null)
                {
                    return;
                }

            // Get the player who took damage
            Player hitPlayer = __instance.GetComponent<Player>();
            if (hitPlayer == null)
            {
                hitPlayer = __instance.GetComponentInParent<Player>();
            }
            if (hitPlayer == null)
            {
                return;
            }

            // Don't apply to self
            if (hitPlayer.playerID == damagingPlayer.playerID)
            {
                return;
            }

            // Check if attacker has burn
            var burnData = damagingPlayer.GetComponent<Effects.BurnAttackData>();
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

            // Check if attacker has wet
            var wetData = damagingPlayer.GetComponent<Effects.WetAttackData>();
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

            // Check if attacker has freeze
            var freezeData = damagingPlayer.GetComponent<Effects.FreezeAttackData>();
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

            // Deep Ocean applies effects via BubbleBullet component, not on damage
            // No need to check for DeepOceanAttackData here
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogError($"[NMC] HealthHandler patch error: {e.Message}");
            }
        }
    }
}
