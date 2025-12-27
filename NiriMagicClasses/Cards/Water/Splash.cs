using UnboundLib.Cards;
using UnityEngine;
using NiriMagicClasses.Effects;

namespace NiriMagicClasses.Cards.Water
{
    /// <summary>
    /// Splash - Water class card (Uncommon)
    /// +2s wet duration, -20% bullet speed
    /// </summary>
    public class Splash : MagicCardBase
    {
        protected override string GetTitle() => "Splash";
        protected override string GetDescription() => "Soak your enemies longer";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Water;
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Wet Duration",
                    amount = "+2s",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                },
                new CardInfoStat
                {
                    positive = false,
                    stat = "Bullet Speed",
                    amount = "-20%",
                    simepleAmount = CardInfoStat.SimpleAmount.aLittleBitOf
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            gun.projectileSpeed = 0.8f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Find WetAttackData and extend duration
            var wetData = player.GetComponent<WetAttackData>();
            if (wetData != null)
            {
                wetData.duration += 2f;
            }
        }
    }
}
