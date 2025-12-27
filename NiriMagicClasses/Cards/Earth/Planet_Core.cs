using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Earth
{
    /// <summary>
    /// Mass - Planet Rare card
    /// Adds many planets
    /// </summary>
    public class Planet_Core : MagicCardBase
    {
        protected override string GetTitle() => "Large Mass";
        protected override string GetDescription() => "Massive gravitational pull attracts more planets";

        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Earth;
        protected override CardManager.EvolutionType? GetEvolutionType() => CardManager.EvolutionType.Plant;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Planets",
                    amount = "+3",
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

            var orbital = player.GetComponent<Effects.PlanetOrbitalSystem>();
            if (orbital != null)
            {
                orbital.satelliteCount += 3;
                orbital.RebuildSatellites();
            }
        }
    }
}
