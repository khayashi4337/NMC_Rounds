using UnboundLib.Cards;
using UnityEngine;
using NiriMagicClasses.Effects;

namespace NiriMagicClasses.Cards.Fire
{
    /// <summary>
    /// Prism Refraction - Prism class Uncommon
    /// Adds more orbiting prisms
    /// </summary>
    public class Prism_Refraction : MagicCardBase
    {
        protected override string GetTitle() => "Focus";
        protected override string GetDescription() => "More prisms to reflect your light";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Fire;
        protected override CardManager.EvolutionType? GetEvolutionType() => CardManager.EvolutionType.Prism;

        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Rainbow Beam DMG",
                    amount = "+7% → +13%",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
                },
                new CardInfoStat
                {
                    positive = false,
                    stat = "Block Cooldown",
                    amount = "+10%",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            // Add block cooldown debuff (+10%)
            block.cdMultiplier += 0.1f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Increase prism beam damage from 7% to 13%
            var orbital = player.GetComponent<PrismOrbital>();
            if (orbital != null)
            {
                orbital.beamDamagePercent = 0.13f; // Change from 7% to 13% (+6%)
            }

            Debug.Log($"[{NiriMagicClasses.ModInitials}] Refraction applied to Player {player.playerID}");
        }
    }
}
