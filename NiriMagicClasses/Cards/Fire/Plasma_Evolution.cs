using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Fire
{
    /// <summary>
    /// Fire evolution card - Plasma
    /// Unlocks the Plasma card pool and blocks Fire base cards
    /// Grants Plasma Overcharge system - charge over time, use shield to load charge into next shot
    /// </summary>
    public class Plasma_Evolution : EvolutionCardBase
    {
        protected override string GetTitle() => "Plasma Power";
        protected override string GetDescription() => "Gain Plasma Overcharge system\nCharge over time, use shield to empower next shot\nUnlocks Plasma class cards";

        protected override CardInfo.Rarity GetRarity()
        {
            return CardInfo.Rarity.Uncommon;
        }

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Fire;
        protected override CardManager.EvolutionType GetEvolution() => CardManager.EvolutionType.Plasma;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Overcharge System",
                    amount = "Enabled",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Max Charge",
                    amount = "5 levels",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Damage",
                    amount = "+30%",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            // Slight damage boost
            gun.damage = 1.3f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Add Plasma Overcharge System
            var overchargeSystem = player.gameObject.GetComponent<Effects.PlasmaOverchargeSystem>();
            if (overchargeSystem == null)
            {
                overchargeSystem = player.gameObject.AddComponent<Effects.PlasmaOverchargeSystem>();
                overchargeSystem.maxChargeLevel = 5;
                overchargeSystem.chargeRate = 0.5f; // 0.5 charge per second (10 seconds for max charge)
            }

            // Set plasma (red) bullet color
            Utils.BulletColorChanger.SetBulletColor(gun, new Color(1f, 0f, 0f)); // Red

            // Hook projectile spawn to apply overcharge effects
            gun.ShootPojectileAction += (GameObject projectile) =>
            {
                var overcharge = player.GetComponent<Effects.PlasmaOverchargeSystem>();
                if (overcharge != null && overcharge.HasLoadedShot())
                {
                    int chargeLevel = overcharge.ConsumeLoadedCharge();
                    var chargeBullet = projectile.AddComponent<Effects.PlasmaOverchargeBullet>();
                    chargeBullet.chargeLevel = chargeLevel;
                }
            };
        }
    }
}
