using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Wind
{
    /// <summary>
    /// Space Evolution - Wind evolution card
    /// Unlocks Space class cards
    /// </summary>
    public class Space_Evolution : EvolutionCardBase
    {
        protected override string GetTitle() => "Dimensional Power";
        protected override string GetDescription() => "Teleport system: Hold Block to aim\nSwaps objects between two locations\nUnlocks Space class cards";

        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Wind;
        protected override CardManager.EvolutionType GetEvolution() => CardManager.EvolutionType.Space;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Teleport Radius",
                    amount = "3.5",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
                },
                new CardInfoStat
                {
                    positive = false,
                    stat = "Cooldown",
                    amount = "15s",
                    simepleAmount = CardInfoStat.SimpleAmount.aLittleBitOf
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

            // Add space teleport system
            var teleportSystem = player.gameObject.GetComponent<Effects.SpaceTeleportSystem>();
            if (teleportSystem == null)
            {
                teleportSystem = player.gameObject.AddComponent<Effects.SpaceTeleportSystem>();
            }

            // Set bullet color to cyan (Space)
            Utils.BulletColorChanger.SetBulletColor(gun, new Color(0f, 1f, 1f));
        }
    }
}
