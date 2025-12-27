using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Earth
{
    /// <summary>
    /// Gravity Mastery - Gravity Rare card
    /// Ultimate gravity control with damage boost
    /// </summary>
    public class Gravity_Mastery : MagicCardBase
    {
        protected override string GetTitle() => "Gravity Mastery";
        protected override string GetDescription() => "Master of gravity manipulation\nMaximum mobility and power";

        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Earth;
        protected override CardManager.EvolutionType? GetEvolutionType() => CardManager.EvolutionType.Gravity;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Damage",
                    amount = "+40%",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Jump Height",
                    amount = "+30%",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Bullet Speed",
                    amount = "+30%",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            gun.damage = 1.4f;
            gun.projectileSpeed = 1.3f;
            statModifiers.jump = 1.3f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);
        }
    }
}
