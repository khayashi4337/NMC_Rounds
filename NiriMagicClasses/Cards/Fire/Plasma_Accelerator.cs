using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Fire
{
    /// <summary>
    /// Plasma class card - Uncommon
    /// Increases plasma charge rate
    /// </summary>
    public class Plasma_Accelerator : MagicCardBase
    {
        protected override string GetTitle() => "Supercharge";
        protected override string GetDescription() => "Accelerate plasma energy accumulation";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Fire;
        protected override CardManager.EvolutionType? GetEvolutionType() => CardManager.EvolutionType.Plasma;

        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Charge Rate",
                    amount = "+50%",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Increase charge rate
            var overchargeSystem = player.GetComponent<Effects.PlasmaOverchargeSystem>();
            if (overchargeSystem != null)
            {
                overchargeSystem.chargeRate *= 1.5f; // +50% charge rate
            }
        }
    }
}
