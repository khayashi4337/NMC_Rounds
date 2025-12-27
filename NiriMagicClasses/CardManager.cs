using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace NiriMagicClasses
{
    /// <summary>
    /// Manages card spawning probabilities and evolution state
    /// </summary>
    public static class CardManager
    {
        // Spawn weight multiplier for class cards (higher = more likely to appear)
        public const float CLASS_CARD_SPAWN_MULTIPLIER = 2.0f;

        // Track which players have which evolutions
        private static Dictionary<int, HashSet<EvolutionType>> playerEvolutions = new Dictionary<int, HashSet<EvolutionType>>();

        // Track which players have which base classes
        private static Dictionary<int, HashSet<ElementType>> playerBaseClasses = new Dictionary<int, HashSet<ElementType>>();

        public enum EvolutionType
        {
            Prism,
            Plasma,
            Symphony,
            DeepOcean,
            Space,
            Thunder,
            Gravity,
            Plant
        }

        /// <summary>
        /// Register an evolution for a player
        /// </summary>
        public static void RegisterEvolution(int playerId, EvolutionType evolution)
        {
            if (!playerEvolutions.ContainsKey(playerId))
            {
                playerEvolutions[playerId] = new HashSet<EvolutionType>();
            }

            playerEvolutions[playerId].Add(evolution);
            Debug.Log($"[NMC] Player {playerId} evolved to {evolution}");
        }

        /// <summary>
        /// Check if a player has a specific evolution
        /// </summary>
        public static bool HasEvolution(int playerId, EvolutionType evolution)
        {
            if (!playerEvolutions.ContainsKey(playerId))
            {
                return false;
            }

            return playerEvolutions[playerId].Contains(evolution);
        }

        /// <summary>
        /// Check if player has any Fire evolution (Prism or Plasma)
        /// </summary>
        public static bool HasFireEvolution(int playerId)
        {
            return HasEvolution(playerId, EvolutionType.Prism) || HasEvolution(playerId, EvolutionType.Plasma);
        }

        /// <summary>
        /// Check if player has any Water evolution (Symphony or DeepOcean)
        /// </summary>
        public static bool HasWaterEvolution(int playerId)
        {
            return HasEvolution(playerId, EvolutionType.Symphony) || HasEvolution(playerId, EvolutionType.DeepOcean);
        }

        /// <summary>
        /// Check if player has any Wind evolution (Space or Thunder)
        /// </summary>
        public static bool HasWindEvolution(int playerId)
        {
            return HasEvolution(playerId, EvolutionType.Space) || HasEvolution(playerId, EvolutionType.Thunder);
        }

        /// <summary>
        /// Check if player has any Earth evolution (Gravity or Plant)
        /// </summary>
        public static bool HasEarthEvolution(int playerId)
        {
            return HasEvolution(playerId, EvolutionType.Gravity) || HasEvolution(playerId, EvolutionType.Plant);
        }

        /// <summary>
        /// Get the base class element from an evolution type
        /// </summary>
        public static ElementType GetElementFromEvolution(EvolutionType evolution)
        {
            switch (evolution)
            {
                case EvolutionType.Prism:
                case EvolutionType.Plasma:
                    return ElementType.Fire;
                case EvolutionType.Symphony:
                case EvolutionType.DeepOcean:
                    return ElementType.Water;
                case EvolutionType.Space:
                case EvolutionType.Thunder:
                    return ElementType.Wind;
                case EvolutionType.Gravity:
                case EvolutionType.Plant:
                    return ElementType.Earth;
                default:
                    return ElementType.None;
            }
        }

        /// <summary>
        /// Register a base class for a player
        /// </summary>
        public static void RegisterBaseClass(int playerId, ElementType element)
        {
            if (element == ElementType.None) return;

            if (!playerBaseClasses.ContainsKey(playerId))
            {
                playerBaseClasses[playerId] = new HashSet<ElementType>();
            }

            playerBaseClasses[playerId].Add(element);
            Debug.Log($"[NMC] Player {playerId} acquired base class {element}");
        }

        /// <summary>
        /// Check if a player has a specific base class
        /// </summary>
        public static bool HasBaseClass(int playerId, ElementType element)
        {
            if (element == ElementType.None) return false;

            if (!playerBaseClasses.ContainsKey(playerId))
            {
                return false;
            }

            return playerBaseClasses[playerId].Contains(element);
        }

        /// <summary>
        /// Clear all evolution data (for new game)
        /// </summary>
        public static void ClearEvolutions()
        {
            playerEvolutions.Clear();
            playerBaseClasses.Clear();
            Debug.Log("[NMC] Evolution and base class data cleared");
        }

        public enum ElementType
        {
            None,
            Fire,
            Water,
            Wind,
            Earth
        }
    }
}
