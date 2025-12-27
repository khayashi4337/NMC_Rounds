using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Wind
{
    /// <summary>
    /// Thunder Evolution - Wind evolution card (Thunder/Lightning)
    /// Unlocks Thunder class cards
    /// </summary>
    public class Thunder_Evolution : EvolutionCardBase
    {
        protected override string GetTitle() => "Thunder Power";
        protected override string GetDescription() => "Electric bullets with lightning aura\nStrikes lightning on impact\nUnlocks Thunder class cards";

        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Wind;
        protected override CardManager.EvolutionType GetEvolution() => CardManager.EvolutionType.Thunder;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Lightning Aura",
                    amount = "Active",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Lightning Strike",
                    amount = "On Impact",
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

            // Add vibration attack data
            var vibrationData = player.gameObject.GetComponent<Effects.VibrationAttackData>();
            if (vibrationData == null)
            {
                vibrationData = player.gameObject.AddComponent<Effects.VibrationAttackData>();
            }
            vibrationData.isActive = true;
            vibrationData.lightningDamageMultiplier = 1.0f;

            // Change bullet color to yellow-green (Thunder)
            Utils.BulletColorChanger.SetBulletColor(gun, new Color(0.5f, 1f, 0f));
        }
    }
}
