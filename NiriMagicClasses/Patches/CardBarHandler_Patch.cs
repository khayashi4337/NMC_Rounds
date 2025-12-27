using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace NiriMagicClasses.Patches
{
    /// <summary>
    /// Patch CardBarHandler to filter cards based on CardManager state
    /// </summary>
    [HarmonyPatch(typeof(CardBarHandler))]
    class CardBarHandler_Patch
    {
        [HarmonyPatch("Rebuild")]
        [HarmonyPrefix]
        static void Rebuild_Prefix(CardBarHandler __instance, ref CardInfo[] ___cards, Player ___player)
        {
            try
            {
                if (___cards == null || ___player == null)
                {
                    return;
                }

                // Filter out cards that the player cannot pick
                var filteredCards = new List<CardInfo>();

                foreach (var card in ___cards)
                {
                    if (card == null) continue;

                    // Try to filter NMC cards, include others
                    bool canPick = CanPlayerPickNMCCard(___player.playerID, card.cardName);
                    if (canPick)
                    {
                        filteredCards.Add(card);
                    }
                }

                // Replace the cards array with filtered cards
                ___cards = filteredCards.ToArray();
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogError($"[NMC] CardBarHandler patch error: {e.Message}");
            }
        }

        private static bool CanPlayerPickNMCCard(int playerId, string cardName)
        {
            // Base class KEY cards (always available)
            if (cardName == "Fire Grimoire" || cardName == "Water Grimoire" ||
                cardName == "Wind Grimoire" || cardName == "Earth Grimoire")
            {
                return true;
            }

            // Fire base class cards
            if (cardName == "Spreading Fire" || cardName == "Burning")
            {
                return CardManager.HasBaseClass(playerId, CardManager.ElementType.Fire);
            }

            // Fire evolution cards
            if (cardName == "Prism Power" || cardName == "Plasma Power")
            {
                return CardManager.HasBaseClass(playerId, CardManager.ElementType.Fire);
            }

            // Prism class cards (specific names, not StartsWith)
            if (cardName == "Focus" || cardName == "Psychedelic")
            {
                return CardManager.HasEvolution(playerId, CardManager.EvolutionType.Prism);
            }

            // Plasma class cards (specific names, not StartsWith to exclude evolution)
            if (cardName == "Supercharge" || cardName == "Power Cell")
            {
                return CardManager.HasEvolution(playerId, CardManager.EvolutionType.Plasma);
            }

            // Water base class cards
            if (cardName == "Splash" || cardName == "Tidal Wave")
            {
                return CardManager.HasBaseClass(playerId, CardManager.ElementType.Water);
            }

            // Water evolution cards
            if (cardName == "Symphony Power" || cardName == "Deep Ocean Power")
            {
                return CardManager.HasBaseClass(playerId, CardManager.ElementType.Water);
            }

            // Symphony class cards (specific names)
            if (cardName == "Chord" || cardName == "Harmony")
            {
                return CardManager.HasEvolution(playerId, CardManager.EvolutionType.Symphony);
            }

            // Deep Ocean class cards (specific names)
            if (cardName == "Pressure" || cardName == "Dark Shark")
            {
                return CardManager.HasEvolution(playerId, CardManager.EvolutionType.DeepOcean);
            }

            // Wind base class cards
            if (cardName == "Storm" || cardName == "Tailwind")
            {
                return CardManager.HasBaseClass(playerId, CardManager.ElementType.Wind);
            }

            // Wind evolution cards
            if (cardName == "Thunder Power" || cardName == "Dimensional Power")
            {
                return CardManager.HasBaseClass(playerId, CardManager.ElementType.Wind);
            }

            // Thunder class cards (specific names)
            if (cardName == "Power Surge" || cardName == "Lightning Strike")
            {
                return CardManager.HasEvolution(playerId, CardManager.EvolutionType.Thunder);
            }

            // Space class cards (specific names)
            if (cardName == "Dimensional Penetration" || cardName == "Spatial Distortion")
            {
                return CardManager.HasEvolution(playerId, CardManager.EvolutionType.Space);
            }

            // Earth base class cards
            if (cardName == "Stone Barrier" || cardName == "Earth Fortress")
            {
                return CardManager.HasBaseClass(playerId, CardManager.ElementType.Earth);
            }

            // Earth evolution cards
            if (cardName == "Gravity Power" || cardName == "Planet Power")
            {
                return CardManager.HasBaseClass(playerId, CardManager.ElementType.Earth);
            }

            // Gravity class cards (StartsWith works here)
            if (cardName == "Gravity Field" || cardName == "Gravity Mastery")
            {
                return CardManager.HasEvolution(playerId, CardManager.EvolutionType.Gravity);
            }

            // Planet class cards (specific names)
            if (cardName == "Asteroid" || cardName == "Large Mass")
            {
                return CardManager.HasEvolution(playerId, CardManager.EvolutionType.Plant);
            }

            // Unknown card (not NMC card), allow it
            return true;
        }
    }
}
