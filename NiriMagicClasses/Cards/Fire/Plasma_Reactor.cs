using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Fire
{
    /// <summary>
    /// Plasma class card - Rare
    /// Increases maximum plasma charge capacity
    /// </summary>
    public class Plasma_Reactor : MagicCardBase
    {
        protected override string GetTitle() => "Power Cell";
        protected override string GetDescription() => "Expand plasma containment to reach level 7";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Fire;
        protected override CardManager.EvolutionType? GetEvolutionType() => CardManager.EvolutionType.Plasma;

        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Max Charge",
                    amount = "5 → 7",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Damage",
                    amount = "+20%",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            gun.damage = 1.2f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Increase max charge capacity
            var overchargeSystem = player.GetComponent<Effects.PlasmaOverchargeSystem>();
            if (overchargeSystem != null)
            {
                overchargeSystem.maxChargeLevel = 7; // Increase from 5 to 7
            }
        }
    }
}
