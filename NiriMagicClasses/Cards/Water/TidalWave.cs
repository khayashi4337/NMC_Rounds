using UnboundLib.Cards;
using UnityEngine;
using NiriMagicClasses.Effects;

namespace NiriMagicClasses.Cards.Water
{
    /// <summary>
    /// Tidal Wave - Water class card (Rare)
    /// +4s wet duration, +30% bullet size, -20% damage
    /// </summary>
    public class TidalWave : MagicCardBase
    {
        protected override string GetTitle() => "Tidal Wave";
        protected override string GetDescription() => "Overwhelming water surge";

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
                    positive = true,
                    stat = "Bullet Size",
                    amount = "+20%",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
                },
                new CardInfoStat
                {
                    positive = false,
                    stat = "Damage",
                    amount = "-10%",
                    simepleAmount = CardInfoStat.SimpleAmount.aLittleBitOf
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            gun.damage = 0.9f;
            gun.projectileSize = 1.2f;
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
