using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Fire
{
    /// <summary>
    /// Intense Burn (火傷) - Fire class Uncommon card
    /// -30% damage, +5s burn duration
    /// </summary>
    public class IntenseBurn : MagicCardBase
    {
        protected override string GetTitle() => "Burning";
        protected override string GetDescription() => "Your flames burn longer and deeper";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Fire;
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Burn Duration",
                    amount = "+5s",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
                },
                new CardInfoStat
                {
                    positive = false,
                    stat = "Damage",
                    amount = "-30%",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            // Reduce damage significantly
            gun.damage = 0.7f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Find BurnAttackData and extend duration
            var burnData = player.GetComponent<Effects.BurnAttackData>();
            if (burnData != null)
            {
                burnData.duration += 5f;
            }
        }
    }
}
