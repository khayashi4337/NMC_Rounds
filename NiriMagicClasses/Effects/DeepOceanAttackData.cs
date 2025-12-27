using UnityEngine;
using System.Collections.Generic;

namespace NiriMagicClasses.Effects
{
    /// <summary>
    /// Data component attached to Player
    /// Tracks which bubble types are unlocked for this player
    /// </summary>
    public class DeepOceanAttackData : MonoBehaviour
    {
        // Unlocked bubble types
        private HashSet<BubbleType> unlockedTypes = new HashSet<BubbleType>();

        // Probability weights for each type
        private Dictionary<BubbleType, float> typeWeights = new Dictionary<BubbleType, float>()
        {
            { BubbleType.Normal, 45f },
            { BubbleType.Freeze, 30f },
            { BubbleType.Salt, 25f },
            { BubbleType.Darkness, 0f },  // Unlocked by card
            { BubbleType.Erosion, 0f }     // Unlocked by card
        };

        /// <summary>
        /// Enable a bubble type
        /// </summary>
        public void EnableBubbleType(BubbleType type)
        {
            if (!unlockedTypes.Contains(type))
            {
                unlockedTypes.Add(type);
                Debug.Log($"[DeepOcean] Bubble type {type} unlocked");
            }
        }

        /// <summary>
        /// Check if a bubble type is unlocked
        /// </summary>
        public bool IsBubbleTypeUnlocked(BubbleType type)
        {
            return unlockedTypes.Contains(type);
        }

        /// <summary>
        /// Get a random bubble type based on unlocked types and weights
        /// </summary>
        public BubbleType GetRandomBubbleType()
        {
            // Calculate total weight of unlocked types
            float totalWeight = 0f;
            foreach (var type in unlockedTypes)
            {
                totalWeight += typeWeights[type];
            }

            if (totalWeight <= 0f)
            {
                return BubbleType.Normal; // Fallback
            }

            // Random selection
            float random = Random.Range(0f, totalWeight);
            float cumulative = 0f;

            foreach (var type in unlockedTypes)
            {
                cumulative += typeWeights[type];
                if (random <= cumulative)
                {
                    return type;
                }
            }

            return BubbleType.Normal; // Fallback
        }

        /// <summary>
        /// Unlock advanced bubble types (Darkness and Erosion)
        /// Called by DeepOcean_Abyss card
        /// </summary>
        public void UnlockAdvancedTypes()
        {
            EnableBubbleType(BubbleType.Darkness);
            EnableBubbleType(BubbleType.Erosion);

            // Adjust weights when advanced types are unlocked
            // Reduce Normal probability to make room
            typeWeights[BubbleType.Normal] = 35f;
            typeWeights[BubbleType.Freeze] = 25f;
            typeWeights[BubbleType.Salt] = 20f;
            typeWeights[BubbleType.Darkness] = 10f;
            typeWeights[BubbleType.Erosion] = 10f;
        }
    }
}
