using UnboundLib.Cards;
using UnityEngine;
using NiriMagicClasses.Effects;
using NiriMagicClasses.Utils;

namespace NiriMagicClasses.Cards.Water
{
    /// <summary>
    /// Water Mage - Base Water class card (Common)
    /// Blue bullets, applies 3s wet (movement speed -20%), -15% damage
    /// </summary>
    public class WaterMage : MagicCardBase
    {
        protected override string GetTitle() => "Water Grimoire";
        protected override string GetDescription() => "Drench your enemies with water";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Water;
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Common;
        protected override bool IsBaseClassKeyCard() => true;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Wet",
                    amount = "3s",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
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

            gun.damage = 0.85f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Set bullet color to blue
            Utils.BulletColorChanger.SetBulletColor(gun, new Color(0f, 0.5f, 1f)); // Blue

            // Add wet attack data to player (Harmony patch will check this)
            var wetData = player.gameObject.GetComponent<WetAttackData>();
            if (wetData == null)
            {
                wetData = player.gameObject.AddComponent<WetAttackData>();
            }
            wetData.duration = 3f;
            wetData.isActive = true;
        }
    }
}
