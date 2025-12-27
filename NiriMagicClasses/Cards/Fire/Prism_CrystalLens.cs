using UnboundLib.Cards;
using UnityEngine;
using NiriMagicClasses.Effects;

namespace NiriMagicClasses.Cards.Fire
{
    /// <summary>
    /// Crystal Lens - Prism class Rare card
    /// Massive prism upgrades
    /// </summary>
    public class Prism_CrystalLens : MagicCardBase
    {
        protected override string GetTitle() => "Psychedelic";
        protected override string GetDescription() => "Perfect prism reflection system";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Fire;
        protected override CardManager.EvolutionType? GetEvolutionType() => CardManager.EvolutionType.Prism;

        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Prisms",
                    amount = "+4",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
                },
                new CardInfoStat
                {
                    positive = false,
                    stat = "Damage",
                    amount = "-15%",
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

            // Reduce damage by 15%
            gun.damage = 0.85f;

            // Add block cooldown debuff (+10%)
            block.cdMultiplier += 0.1f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Add 4 more prisms
            var orbital = player.GetComponent<PrismOrbital>();
            if (orbital != null)
            {
                orbital.prismCount += 4;
                orbital.RebuildPrisms(); // Rebuild prisms to apply new count
            }

            Debug.Log($"[{NiriMagicClasses.ModInitials}] Crystal Lens (Rare) applied to Player {player.playerID}");
        }
    }
}
