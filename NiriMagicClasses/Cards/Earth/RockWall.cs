using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Earth
{
    /// <summary>
    /// Rock Wall - Earth Common card
    /// Increases obstacle size and duration
    /// </summary>
    public class RockWall : MagicCardBase
    {
        protected override string GetTitle() => "Stone Barrier";
        protected override string GetDescription() => "Larger and longer-lasting obstacles";

        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Common;

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Earth;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Obstacle Size",
                    amount = "+50%",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Obstacle Duration",
                    amount = "+3s",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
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

            var earthData = player.GetComponent<Effects.EarthAttackData>();
            if (earthData != null)
            {
                earthData.obstacleRadius *= 1.5f;
                earthData.obstacleDuration += 3f;
            }
        }
    }
}
