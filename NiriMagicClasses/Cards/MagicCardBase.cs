using UnboundLib.Cards;
using UnityEngine;
using CardChoiceSpawnUniqueCardPatch.CustomCategories;

namespace NiriMagicClasses.Cards
{
    /// <summary>
    /// Base class for all NMC cards with automatic spawn weight boosting
    /// </summary>
    public abstract class MagicCardBase : CustomCard
    {
        // Override to specify which element this card belongs to
        protected abstract CardManager.ElementType GetElementType();

        // Override to specify if this is an evolution card
        protected virtual bool IsEvolutionCard() => false;

        // Override to specify which evolution this card belongs to (if any)
        protected virtual CardManager.EvolutionType? GetEvolutionType() => null;

        // Override to specify if this is a base class KEY card (e.g., Fire Mage, Water Mage)
        // Only key cards can appear without having the base class first
        protected virtual bool IsBaseClassKeyCard() => false;

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            // Boost spawn weight for class cards
            cardInfo.allowMultiple = false;

            // Set categories based on card type
            SetupCategories(cardInfo);
        }

        private void SetupCategories(CardInfo cardInfo)
        {
            // Use CardChoiceSpawnUniqueCardPatch categories for compatibility
            // CardBarHandler_Patch provides additional runtime filtering based on CardManager
            var categories = new System.Collections.Generic.List<CardCategory>();

            var element = GetElementType();
            var evolutionType = GetEvolutionType();

            // Assign appropriate base category
            if (element != CardManager.ElementType.None)
            {
                var baseCategory = GetBaseCategory(element);
                if (baseCategory != null)
                {
                    categories.Add(baseCategory);
                }
            }

            // Add evolution category if this card belongs to an evolution
            if (evolutionType.HasValue)
            {
                var evolutionCategory = GetEvolutionCategory(evolutionType.Value);
                if (evolutionCategory != null)
                {
                    categories.Add(evolutionCategory);
                }
            }

            cardInfo.categories = categories.ToArray();
            cardInfo.blacklistedCategories = new CardCategory[0];
        }

        protected override CardThemeColor.CardThemeColorType GetTheme()
        {
            // Default theme based on element
            switch (GetElementType())
            {
                case CardManager.ElementType.Fire:
                    return CardThemeColor.CardThemeColorType.FirepowerYellow;
                case CardManager.ElementType.Water:
                    return CardThemeColor.CardThemeColorType.ColdBlue;
                case CardManager.ElementType.Wind:
                    return CardThemeColor.CardThemeColorType.DefensiveBlue;
                case CardManager.ElementType.Earth:
                    return CardThemeColor.CardThemeColorType.PoisonGreen;
                default:
                    return CardThemeColor.CardThemeColorType.TechWhite;
            }
        }

        public override string GetModName()
        {
            return NiriMagicClasses.ModInitials;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            // Register player progression in CardManager
            if (IsBaseClassKeyCard())
            {
                // Base class KEY card - register base class
                CardManager.RegisterBaseClass(player.playerID, GetElementType());
            }
        }

        public override bool GetEnabled()
        {
            // Always return true here
            // Filtering is done by CardBarHandler_Patch
            return true;
        }

        // Helper method for filtering - called by patch
        public bool CanPlayerPickCard(int playerId)
        {
            var element = GetElementType();
            var evolutionType = GetEvolutionType();

            if (IsBaseClassKeyCard())
            {
                // Base class KEY cards are always available
                return true;
            }
            else if (IsEvolutionCard())
            {
                // Evolution cards require base class
                return CardManager.HasBaseClass(playerId, element);
            }
            else if (evolutionType.HasValue)
            {
                // Evolved class cards require evolution
                return CardManager.HasEvolution(playerId, evolutionType.Value);
            }
            else
            {
                // Base class SUB cards require base class
                return CardManager.HasBaseClass(playerId, element);
            }
        }

        protected override GameObject GetCardArt()
        {
            return null; // Can be overridden for custom art
        }

        // Helper methods to get categories
        private CardCategory GetBaseCategory(CardManager.ElementType element)
        {
            switch (element)
            {
                case CardManager.ElementType.Fire:
                    return NiriMagicClasses.FireBaseCategory;
                case CardManager.ElementType.Water:
                    return NiriMagicClasses.WaterBaseCategory;
                case CardManager.ElementType.Wind:
                    return NiriMagicClasses.WindBaseCategory;
                case CardManager.ElementType.Earth:
                    return NiriMagicClasses.EarthBaseCategory;
                default:
                    return null;
            }
        }

        private CardCategory GetEvolutionCategory(CardManager.EvolutionType evolution)
        {
            switch (evolution)
            {
                case CardManager.EvolutionType.Prism:
                    return NiriMagicClasses.PrismCategory;
                case CardManager.EvolutionType.Plasma:
                    return NiriMagicClasses.PlasmaCategory;
                case CardManager.EvolutionType.Symphony:
                    return NiriMagicClasses.SymphonyCategory;
                case CardManager.EvolutionType.DeepOcean:
                    return NiriMagicClasses.DeepOceanCategory;
                case CardManager.EvolutionType.Space:
                    return NiriMagicClasses.SpaceCategory;
                case CardManager.EvolutionType.Thunder:
                    return NiriMagicClasses.ThunderCategory;
                case CardManager.EvolutionType.Gravity:
                    return NiriMagicClasses.GravityCategory;
                case CardManager.EvolutionType.Plant:
                    return NiriMagicClasses.PlantCategory;
                default:
                    return null;
            }
        }
    }
}
