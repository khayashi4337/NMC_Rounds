using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Wind
{
    public class Space_Dimension : MagicCardBase
    {
        protected override string GetTitle() => "Dimensional Penetration";
        protected override string GetDescription() => "Reduce teleport cooldown";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Wind;
        protected override CardManager.EvolutionType? GetEvolutionType() => CardManager.EvolutionType.Space;
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Teleport Cooldown",
                    amount = "-3s",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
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

            // Reduce teleport cooldown by 3 seconds
            var teleportSystem = player.GetComponent<Effects.SpaceTeleportSystem>();
            if (teleportSystem != null)
            {
                teleportSystem.cooldownTime -= 3f;
            }
        }
    }
}
