using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Wind
{
    /// <summary>
    /// Tailwind - Wind sub card
    /// Increases jump height and bullet lifetime
    /// </summary>
    public class Tailwind : MagicCardBase
    {
        protected override string GetTitle() => "Tailwind";
        protected override string GetDescription() => "Wind carries you and your bullets further";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Wind;
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Jumps",
                    amount = "+1",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Movement Speed",
                    amount = "+30%",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            statModifiers.numberOfJumps += 1;
            statModifiers.movementSpeed = 1.3f;
        }
    }
}
