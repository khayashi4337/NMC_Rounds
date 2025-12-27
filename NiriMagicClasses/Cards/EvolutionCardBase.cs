using UnboundLib.Cards;
using UnityEngine;
using System.Linq;
using CardChoiceSpawnUniqueCardPatch.CustomCategories;

namespace NiriMagicClasses.Cards
{
    /// <summary>
    /// Base class for evolution cards that unlock new card pools
    /// </summary>
    public abstract class EvolutionCardBase : MagicCardBase
    {
        protected override bool IsEvolutionCard() => true;

        // Must be implemented by evolution cards
        protected abstract CardManager.EvolutionType GetEvolution();

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);
            // MagicCardBase already handles category setup correctly
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Register evolution for this player
            CardManager.RegisterEvolution(player.playerID, GetEvolution());
        }

        private CardCategory GetBaseCategoryForEvolution(CardManager.EvolutionType evolution)
        {
            var element = CardManager.GetElementFromEvolution(evolution);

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

        private CardCategory GetEvolutionCategoryForEvolution(CardManager.EvolutionType evolution)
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
