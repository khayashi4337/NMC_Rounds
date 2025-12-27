using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Water
{
    /// <summary>
    /// Harmony - Symphony evolved card (Rare)
    /// Reduces performance duration by 2 seconds
    /// </summary>
    public class Symphony_Harmony : MagicCardBase
    {
        protected override string GetTitle() => "Harmony";
        protected override string GetDescription() => "Faster melody cycling\nPlay more songs in battle";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Water;
        protected override CardManager.EvolutionType? GetEvolutionType() => CardManager.EvolutionType.Symphony;
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Performance Duration",
                    amount = "-2 seconds",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Ammo",
                    amount = "+2",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Reload Speed",
                    amount = "+30%",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            gun.ammo = 2;
            gun.reloadTime = 0.7f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Reduce performance duration by 2 seconds
            var noteSystem = player.GetComponent<Effects.NoteSlotSystem>();
            if (noteSystem != null)
            {
                noteSystem.ReducePerformanceDuration(2f);
                Debug.Log("[Symphony] Harmony card added - Performance duration reduced by 2s");
            }
            else
            {
                Debug.LogWarning("[Symphony] Harmony card added but no NoteSlotSystem found!");
            }
        }
    }
}
