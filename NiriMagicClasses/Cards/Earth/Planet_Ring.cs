using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Earth
{
    /// <summary>
    /// Asteroid - Planet Uncommon card
    /// Adds planets and asteroid belt
    /// </summary>
    public class Planet_Ring : MagicCardBase
    {
        protected override string GetTitle() => "Asteroid";
        protected override string GetDescription() => "Adds planets and asteroid belt between 4th and 5th planets";

        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;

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
                    amount = "+2",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Asteroid Belt",
                    amount = "Added",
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
                orbital.satelliteCount += 2;
                orbital.hasAsteroidBelt = true; // Enable asteroid belt
                orbital.RebuildSatellites();
            }
        }
    }
}
