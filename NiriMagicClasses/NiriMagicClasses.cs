using BepInEx;
using UnboundLib;
using UnboundLib.Cards;
using HarmonyLib;
using CardChoiceSpawnUniqueCardPatch.CustomCategories;
using System.Collections;
using UnityEngine;

namespace NiriMagicClasses
{
    [BepInDependency("com.willis.rounds.unbound", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("pykess.rounds.plugins.moddingutils", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("pykess.rounds.plugins.cardchoicespawnuniquecardpatch", BepInDependency.DependencyFlags.HardDependency)]
    [BepInPlugin(ModId, ModName, Version)]
    [BepInProcess("Rounds.exe")]
    public class NiriMagicClasses : BaseUnityPlugin
    {
        private const string ModId = "com.niri.rounds.nirimagicclasses";
        private const string ModName = "NiriMagicClasses";
        public const string Version = "1.0.0";
        public const string ModInitials = "NMC";

        // Card Categories
        public static CardCategory FireBaseCategory;
        public static CardCategory WaterBaseCategory;
        public static CardCategory WindBaseCategory;
        public static CardCategory EarthBaseCategory;

        public static CardCategory PrismCategory;
        public static CardCategory PlasmaCategory;
        public static CardCategory SymphonyCategory;
        public static CardCategory DeepOceanCategory;
        public static CardCategory SpaceCategory;
        public static CardCategory ThunderCategory;
        public static CardCategory GravityCategory;
        public static CardCategory PlantCategory;

        void Awake()
        {
            try
            {
                var harmony = new Harmony(ModId);
                harmony.PatchAll();
                UnityEngine.Debug.Log($"[{ModInitials}] Harmony patches applied successfully");
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogError($"[{ModInitials}] Error in Awake: {e.Message}\n{e.StackTrace}");
            }
        }

        void Start()
        {
            try
            {
                InitializeCategories();
                RegisterCards();

                // Add hook to reset debuffs at round start
                UnboundLib.GameModes.GameModeManager.AddHook(UnboundLib.GameModes.GameModeHooks.HookPointStart, ResetDebuffsOnRoundStart);

                // Add hook to reset attack data at game end (match end)
                UnboundLib.GameModes.GameModeManager.AddHook(UnboundLib.GameModes.GameModeHooks.HookGameEnd, ResetAttackDataOnGameEnd);

                // Add hook to clear CardManager data when game restarts
                UnboundLib.GameModes.GameModeManager.AddHook(UnboundLib.GameModes.GameModeHooks.HookInitStart, ClearCardManagerData);
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogError($"[{ModInitials}] Error in Start: {e.Message}\n{e.StackTrace}");
            }
        }

        IEnumerator ResetDebuffsOnRoundStart(UnboundLib.GameModes.IGameModeHandler gm)
        {
            // Remove all debuff effects from all players at round start
            foreach (var player in UnityEngine.GameObject.FindObjectsOfType<Player>())
            {
                // Remove burn effects
                var burnEffect = player.GetComponent<Effects.BurnEffect>();
                if (burnEffect != null)
                {
                    UnityEngine.Object.Destroy(burnEffect);
                }

                // Remove wet effects
                var wetEffect = player.GetComponent<Effects.WetEffect>();
                if (wetEffect != null)
                {
                    UnityEngine.Object.Destroy(wetEffect);
                }

                // Remove freeze effects
                var freezeEffect = player.GetComponent<Effects.FreezeEffect>();
                if (freezeEffect != null)
                {
                    UnityEngine.Object.Destroy(freezeEffect);
                }

                // Remove bubble effects
                var bubbleEffect = player.GetComponent<Effects.BubbleEffect>();
                if (bubbleEffect != null)
                {
                    UnityEngine.Object.Destroy(bubbleEffect);
                }

                // Reset Space Teleport System
                var spaceTeleport = player.GetComponent<Effects.SpaceTeleportSystem>();
                if (spaceTeleport != null)
                {
                    UnityEngine.Object.Destroy(spaceTeleport);
                    // Re-add if player has Space evolution
                    if (CardManager.HasEvolution(player.playerID, CardManager.EvolutionType.Space))
                    {
                        player.gameObject.AddComponent<Effects.SpaceTeleportSystem>();
                    }
                }

                // Reset Prism Orbital
                var prismOrbital = player.GetComponent<Effects.PrismOrbital>();
                if (prismOrbital != null)
                {
                    UnityEngine.Object.Destroy(prismOrbital);
                    // Re-add if player has Prism evolution
                    if (CardManager.HasEvolution(player.playerID, CardManager.EvolutionType.Prism))
                    {
                        player.gameObject.AddComponent<Effects.PrismOrbital>();
                    }
                }

                // Reset Gravity Inversion System
                var gravitySystem = player.GetComponent<Effects.GravityInversionSystem>();
                if (gravitySystem != null)
                {
                    UnityEngine.Object.Destroy(gravitySystem);
                    // Re-add if player has Gravity evolution
                    if (CardManager.HasEvolution(player.playerID, CardManager.EvolutionType.Gravity))
                    {
                        player.gameObject.AddComponent<Effects.GravityInversionSystem>();
                    }
                }

                // Reset Planet Orbital System
                var planetOrbital = player.GetComponent<Effects.PlanetOrbitalSystem>();
                if (planetOrbital != null)
                {
                    UnityEngine.Object.Destroy(planetOrbital);
                    // Re-add if player has Planet evolution
                    if (CardManager.HasEvolution(player.playerID, CardManager.EvolutionType.Plant))
                    {
                        player.gameObject.AddComponent<Effects.PlanetOrbitalSystem>();
                    }
                }

                // Reset Plasma Overcharge System
                var plasmaSystem = player.GetComponent<Effects.PlasmaOverchargeSystem>();
                if (plasmaSystem != null)
                {
                    // Save settings before destroying
                    int savedMaxChargeLevel = plasmaSystem.maxChargeLevel;
                    float savedChargeRate = plasmaSystem.chargeRate;

                    UnityEngine.Object.Destroy(plasmaSystem);

                    // Re-add if player has Plasma evolution
                    if (CardManager.HasEvolution(player.playerID, CardManager.EvolutionType.Plasma))
                    {
                        var newPlasmaSystem = player.gameObject.AddComponent<Effects.PlasmaOverchargeSystem>();
                        newPlasmaSystem.maxChargeLevel = savedMaxChargeLevel;
                        newPlasmaSystem.chargeRate = savedChargeRate;
                    }
                }
            }

            yield break;
        }

        IEnumerator ResetAttackDataOnGameEnd(UnboundLib.GameModes.IGameModeHandler gm)
        {
            // Remove all attack data components from all players at game end (match end)
            foreach (var player in UnityEngine.GameObject.FindObjectsOfType<Player>())
            {
                // Remove burn attack data
                var burnData = player.GetComponent<Effects.BurnAttackData>();
                if (burnData != null)
                {
                    UnityEngine.Object.Destroy(burnData);
                }

                // Remove wet attack data
                var wetData = player.GetComponent<Effects.WetAttackData>();
                if (wetData != null)
                {
                    UnityEngine.Object.Destroy(wetData);
                }

                // Remove freeze attack data
                var freezeData = player.GetComponent<Effects.FreezeAttackData>();
                if (freezeData != null)
                {
                    UnityEngine.Object.Destroy(freezeData);
                }

                // Remove deep ocean attack data
                var deepOceanData = player.GetComponent<Effects.DeepOceanAttackData>();
                if (deepOceanData != null)
                {
                    UnityEngine.Object.Destroy(deepOceanData);
                }

                // Remove vibration attack data
                var vibrationData = player.GetComponent<Effects.VibrationAttackData>();
                if (vibrationData != null)
                {
                    UnityEngine.Object.Destroy(vibrationData);
                }

                // Remove earth attack data
                var earthData = player.GetComponent<Effects.EarthAttackData>();
                if (earthData != null)
                {
                    UnityEngine.Object.Destroy(earthData);
                }
            }

            yield break;
        }

        IEnumerator ClearCardManagerData(UnboundLib.GameModes.IGameModeHandler gm)
        {
            // Clear CardManager data when starting a new game
            CardManager.ClearEvolutions();
            yield break;
        }

        private void RegisterCards()
        {
            // Fire base cards (3 cards)
            CustomCard.BuildCard<Cards.Fire.FireMage>();           // Class card
            CustomCard.BuildCard<Cards.Fire.SpreadFire>();         // Common
            CustomCard.BuildCard<Cards.Fire.IntenseBurn>();        // Uncommon
            // Removed: Radiation

            // Fire evolution: Prism (3 cards)
            CustomCard.BuildCard<Cards.Fire.Prism_Evolution>();    // Evolution card
            CustomCard.BuildCard<Cards.Fire.Prism_Refraction>();   // Uncommon
            CustomCard.BuildCard<Cards.Fire.Prism_CrystalLens>();  // Rare
            // Removed: Prism_LightRay, Prism_Spectrum

            // Fire evolution: Plasma (3 cards)
            CustomCard.BuildCard<Cards.Fire.Plasma_Evolution>();   // Evolution card
            CustomCard.BuildCard<Cards.Fire.Plasma_Accelerator>(); // Uncommon
            CustomCard.BuildCard<Cards.Fire.Plasma_Reactor>();     // Rare
            // Removed: Plasma_Burst, Plasma_Overload

            // Water base cards (3 cards)
            CustomCard.BuildCard<Cards.Water.WaterMage>();         // Class card
            CustomCard.BuildCard<Cards.Water.Splash>();            // Common
            CustomCard.BuildCard<Cards.Water.TidalWave>();         // Uncommon
            // Removed: Pressure

            // Water evolution: Symphony (3 cards)
            CustomCard.BuildCard<Cards.Water.Symphony_Evolution>();  // Evolution card
            CustomCard.BuildCard<Cards.Water.Symphony_Chord>();      // Uncommon
            CustomCard.BuildCard<Cards.Water.Symphony_Harmony>();    // Rare

            // Water evolution: Deep Ocean (3 cards)
            CustomCard.BuildCard<Cards.Water.DeepOcean_Evolution>();  // Evolution card
            CustomCard.BuildCard<Cards.Water.DeepOcean_Pressure>();   // Uncommon
            CustomCard.BuildCard<Cards.Water.DeepOcean_Abyss>();      // Rare

            // Wind base cards (3 cards)
            CustomCard.BuildCard<Cards.Wind.WindMage>();           // Class card
            CustomCard.BuildCard<Cards.Wind.Gust>();               // Common
            CustomCard.BuildCard<Cards.Wind.Tailwind>();           // Uncommon
            // Removed: Swiftness

            // Wind evolution: Thunder (3 cards)
            CustomCard.BuildCard<Cards.Wind.Thunder_Evolution>();   // Evolution card
            CustomCard.BuildCard<Cards.Wind.Thunder_Shock>();       // Uncommon
            CustomCard.BuildCard<Cards.Wind.Thunder_Amplitude>();   // Rare
            // Removed: Thunder_Resonance, Thunder_Frequency

            // Wind evolution: Space (3 cards)
            CustomCard.BuildCard<Cards.Wind.Space_Evolution>();    // Evolution card
            CustomCard.BuildCard<Cards.Wind.Space_Distortion>();   // Uncommon
            CustomCard.BuildCard<Cards.Wind.Space_Dimension>();    // Rare
            // Removed: Space_Warp, Space_Void

            // Earth base cards (3 cards)
            CustomCard.BuildCard<Cards.Earth.EarthMage>();         // Class card
            CustomCard.BuildCard<Cards.Earth.RockWall>();          // Common
            CustomCard.BuildCard<Cards.Earth.Fortification>();     // Uncommon

            // Earth evolution: Gravity (3 cards)
            CustomCard.BuildCard<Cards.Earth.Gravity_Evolution>(); // Evolution card
            CustomCard.BuildCard<Cards.Earth.Gravity_Field>();     // Uncommon
            CustomCard.BuildCard<Cards.Earth.Gravity_Mastery>();   // Rare

            // Earth evolution: Planet (3 cards)
            CustomCard.BuildCard<Cards.Earth.Planet_Evolution>();  // Evolution card
            CustomCard.BuildCard<Cards.Earth.Planet_Ring>();       // Uncommon
            CustomCard.BuildCard<Cards.Earth.Planet_Core>();       // Rare

            UnityEngine.Debug.Log($"[{ModInitials}] {ModName} v{Version} loaded - 36 cards registered");
        }

        private void InitializeCategories()
        {
            // Base class categories
            FireBaseCategory = CustomCardCategories.instance.CardCategory("NMC_FireBase");
            WaterBaseCategory = CustomCardCategories.instance.CardCategory("NMC_WaterBase");
            WindBaseCategory = CustomCardCategories.instance.CardCategory("NMC_WindBase");
            EarthBaseCategory = CustomCardCategories.instance.CardCategory("NMC_EarthBase");

            // Evolved class categories
            PrismCategory = CustomCardCategories.instance.CardCategory("NMC_Prism");
            PlasmaCategory = CustomCardCategories.instance.CardCategory("NMC_Plasma");
            SymphonyCategory = CustomCardCategories.instance.CardCategory("NMC_Symphony");
            DeepOceanCategory = CustomCardCategories.instance.CardCategory("NMC_DeepOcean");
            SpaceCategory = CustomCardCategories.instance.CardCategory("NMC_Space");
            ThunderCategory = CustomCardCategories.instance.CardCategory("NMC_Thunder");
            GravityCategory = CustomCardCategories.instance.CardCategory("NMC_Gravity");
            PlantCategory = CustomCardCategories.instance.CardCategory("NMC_Plant");
        }
    }
}
