using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Water
{
    /// <summary>
    /// Deep Ocean class card - Rare
    /// Adds swarm of small sharks around the main shark and increases speed
    /// </summary>
    public class DeepOcean_Abyss : MagicCardBase
    {
        protected override string GetTitle() => "Dark Shark";
        protected override string GetDescription() => "Shark becomes faster\nAdds swarm of 7 small sharks";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Water;
        protected override CardManager.EvolutionType? GetEvolutionType() => CardManager.EvolutionType.DeepOcean;

        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Shark Speed",
                    amount = "+20%",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Shark Swarm",
                    amount = "+7 Small Sharks",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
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

            // Upgrade dark shark system
            var sharkSystem = player.gameObject.GetComponent<Effects.DarkSharkSystem>();
            if (sharkSystem != null)
            {
                sharkSystem.IncreaseSpeed(1.2f); // +20% speed
                sharkSystem.EnableSwarm(7); // Add 7 small sharks
            }

            Debug.Log("[DeepOcean] Dark Shark card added - Shark speed increased and swarm enabled");
        }
    }
}
