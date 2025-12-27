using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Wind
{
    public class Thunder_Shock : MagicCardBase
    {
        protected override string GetTitle() => "Lightning Strike";
        protected override string GetDescription() => "Shockwaves from electric energy";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Wind;
        protected override CardManager.EvolutionType? GetEvolutionType() => CardManager.EvolutionType.Thunder;
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Placeholder",
                    amount = "TBD",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);
        }
    }
}
