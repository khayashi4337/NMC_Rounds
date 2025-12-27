using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Earth
{
    /// <summary>
    /// Planet Evolution - Earth evolution card
    /// Unlocks Planet class cards
    /// Creates orbiting satellites that damage enemies
    /// </summary>
    public class Planet_Evolution : EvolutionCardBase
    {
        protected override string GetTitle() => "Planet Power";
        protected override string GetDescription() => "Orbiting satellites damage enemies\nThree satellites with different orbits\nUnlocks Planet class cards";

        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Earth;
        protected override CardManager.EvolutionType GetEvolution() => CardManager.EvolutionType.Plant;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Satellites",
                    amount = "3",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Satellite Damage",
                    amount = "5/0.5s",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
                },
                new CardInfoStat
                {
                    positive = false,
                    stat = "Movement Speed",
                    amount = "-10%",
                    simepleAmount = CardInfoStat.SimpleAmount.aLittleBitOf
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            // Slight movement penalty due to satellites
            statModifiers.movementSpeed = 0.9f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Add planet orbital system
            var orbital = player.gameObject.GetComponent<Effects.PlanetOrbitalSystem>();
            if (orbital == null)
            {
                orbital = player.gameObject.AddComponent<Effects.PlanetOrbitalSystem>();
            }

            // Set bullet color to dark blue (Planet)
            Utils.BulletColorChanger.SetBulletColor(gun, new Color(0f, 0f, 0.5f));
        }
    }
}
