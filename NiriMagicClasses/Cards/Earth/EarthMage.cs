using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Earth
{
    /// <summary>
    /// Earth Mage - Base Earth class card
    /// Spawns obstacles at bullet impact location
    /// </summary>
    public class EarthMage : MagicCardBase
    {
        protected override string GetTitle() => "Earth Grimoire";
        protected override string GetDescription() => "Bullets create stone obstacles at impact\nObstacles block movement and bullets\nLasts 7 seconds";

        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Common;

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Earth;
        protected override bool IsBaseClassKeyCard() => true;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Stone Obstacles",
                    amount = "Create",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat
                {
                    positive = false,
                    stat = "Damage",
                    amount = "-15%",
                    simepleAmount = CardInfoStat.SimpleAmount.aLittleBitOf
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            // Reduce damage slightly for obstacle creation
            gun.damage = 0.85f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Add earth attack data
            var earthData = player.GetComponent<Effects.EarthAttackData>();
            if (earthData == null)
            {
                earthData = player.gameObject.AddComponent<Effects.EarthAttackData>();
            }
            earthData.isActive = true;
            earthData.obstacleDuration = 7f;
            earthData.obstacleRadius = 1f; // Half of player size

            // Set bullet color to brown (Earth)
            Utils.BulletColorChanger.SetBulletColor(gun, new Color(0.6f, 0.4f, 0.2f));
        }
    }
}
