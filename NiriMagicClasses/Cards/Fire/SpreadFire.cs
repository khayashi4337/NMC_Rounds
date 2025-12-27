using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Fire
{
    /// <summary>
    /// Spread Fire (延焼) - Fire class Uncommon card
    /// -25% damage, +2s to burn duration
    /// </summary>
    public class SpreadFire : MagicCardBase
    {
        protected override string GetTitle() => "Spreading Fire";
        protected override string GetDescription() => "Extend the flames of burning";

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
                    amount = "+2s",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                },
                new CardInfoStat
                {
                    positive = false,
                    stat = "Damage",
                    amount = "-25%",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            // Reduce damage
            gun.damage = 0.75f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Extend burn duration by 2 seconds
            var burnData = player.GetComponent<Effects.BurnAttackData>();
            if (burnData != null)
            {
                burnData.duration += 2f;
            }
        }
    }
}
