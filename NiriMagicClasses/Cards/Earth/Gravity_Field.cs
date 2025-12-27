using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Earth
{
    /// <summary>
    /// Gravity Field - Gravity Uncommon card
    /// Enhanced jump and faster gravity switching
    /// </summary>
    public class Gravity_Field : MagicCardBase
    {
        protected override string GetTitle() => "Gravity Field";
        protected override string GetDescription() => "Enhanced mobility in inverted gravity";

        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Earth;
        protected override CardManager.EvolutionType? GetEvolutionType() => CardManager.EvolutionType.Gravity;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Jump Height",
                    amount = "+50%",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Movement Speed",
                    amount = "+20%",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            statModifiers.jump = 1.5f;
            statModifiers.movementSpeed = 1.2f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);
        }
    }
}
