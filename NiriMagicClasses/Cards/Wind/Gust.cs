using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Wind
{
    /// <summary>
    /// Gust - Wind sub card
    /// Further increases bullet speed
    /// </summary>
    public class Gust : MagicCardBase
    {
        protected override string GetTitle() => "Storm";
        protected override string GetDescription() => "Powerful storm accelerates and empowers your projectiles";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Wind;
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Common;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Bullet Speed",
                    amount = "+60%",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Damage",
                    amount = "+20%",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            gun.projectileSpeed = 1.6f;
            gun.damage = 1.2f;
        }
    }
}
