using UnboundLib.Cards;
using UnityEngine;
using NiriMagicClasses.Effects;
using NiriMagicClasses.Utils;

namespace NiriMagicClasses.Cards.Fire
{
    /// <summary>
    /// Fire Mage - Base Fire class card (Common)
    /// Red bullets, applies 3s burn, -20% damage
    /// </summary>
    public class FireMage : MagicCardBase
    {
        protected override string GetTitle() => "Fire Grimoire";
        protected override string GetDescription() => "Ignite your enemies with burning flames";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Fire;
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Common;
        protected override bool IsBaseClassKeyCard() => true;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Burn",
                    amount = "3s",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                },
                new CardInfoStat
                {
                    positive = false,
                    stat = "Damage",
                    amount = "-20%",
                    simepleAmount = CardInfoStat.SimpleAmount.aLittleBitOf
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            // Reduce damage
            gun.damage = 0.8f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Set bullet color to orange
            Utils.BulletColorChanger.SetBulletColor(gun, new Color(1f, 0.5f, 0f)); // Orange

            // Add burn attack data to player (Harmony patch will check this)
            var burnData = player.gameObject.GetComponent<BurnAttackData>();
            if (burnData == null)
            {
                burnData = player.gameObject.AddComponent<BurnAttackData>();
            }
            burnData.duration = 3f;
            burnData.isActive = true;
        }
    }
}
