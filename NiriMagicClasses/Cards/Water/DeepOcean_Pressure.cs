using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Water
{
    /// <summary>
    /// Deep Ocean class card - Uncommon
    /// Unlocks advanced bubble types and adds darkness effect
    /// </summary>
    public class DeepOcean_Pressure : MagicCardBase
    {
        protected override string GetTitle() => "Pressure";
        protected override string GetDescription() => "Unlock advanced bubbles and darkness\nEnables Darkness and Erosion bubbles";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Water;
        protected override CardManager.EvolutionType? GetEvolutionType() => CardManager.EvolutionType.DeepOcean;

        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Darkness Bubbles",
                    amount = "Unlocked",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Erosion Bubbles",
                    amount = "Unlocked",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Bubble Size",
                    amount = "+15%",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            // Increase bubble size
            gun.projectileSize = 1.15f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Unlock advanced bubble types (Darkness and Erosion)
            var deepOceanData = player.GetComponent<Effects.DeepOceanAttackData>();
            if (deepOceanData != null)
            {
                deepOceanData.UnlockAdvancedTypes();
                Debug.Log("[DeepOcean] Pressure card added - Darkness and Erosion bubbles unlocked");
            }
            else
            {
                Debug.LogWarning("[DeepOcean] Pressure card added but no DeepOceanAttackData found on player!");
            }
        }
    }
}
