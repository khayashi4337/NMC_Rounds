using UnboundLib.Cards;
using UnityEngine;
using NiriMagicClasses.Utils;

namespace NiriMagicClasses.Cards.Wind
{
    /// <summary>
    /// Wind Mage - Base Wind class card (Common)
    /// Green bullets, increases bullet speed and movement speed
    /// </summary>
    public class WindMage : MagicCardBase
    {
        protected override string GetTitle() => "Wind Grimoire";
        protected override string GetDescription() => "Harness the power of wind to increase speed";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Wind;
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Common;
        protected override bool IsBaseClassKeyCard() => true;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Bullet Speed",
                    amount = "+30%",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Movement Speed",
                    amount = "+15%",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            // Increase bullet speed
            gun.projectileSpeed = 1.3f;

            // Increase movement speed
            statModifiers.movementSpeed = 1.15f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Set bullet color to green (wind theme)
            Utils.BulletColorChanger.SetBulletColor(gun, new Color(0f, 1f, 0f)); // Green
        }
    }
}
