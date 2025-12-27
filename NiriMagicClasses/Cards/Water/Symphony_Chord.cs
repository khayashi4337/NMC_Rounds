using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Water
{
    /// <summary>
    /// Chord - Symphony evolved card (Uncommon)
    /// Unlocks the 3rd note type (Shield button)
    /// </summary>
    public class Symphony_Chord : MagicCardBase
    {
        protected override string GetTitle() => "Chord";
        protected override string GetDescription() => "Unlock Shield note type\nAdds 9 new melody patterns";

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Water;
        protected override CardManager.EvolutionType? GetEvolutionType() => CardManager.EvolutionType.Symphony;
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Note Types",
                    amount = "+Shield",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "New Patterns",
                    amount = "+9 Melodies",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Block Cooldown",
                    amount = "-20%",
                    simepleAmount = CardInfoStat.SimpleAmount.aLittleBitOf
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            // Reduce block cooldown
            block.cdMultiplier = 0.8f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Enable note type 3 (shield)
            var noteSystem = player.GetComponent<Effects.NoteSlotSystem>();
            if (noteSystem != null)
            {
                noteSystem.EnableNote3();
                Debug.Log("[Symphony] Chord card added - Shield note unlocked");
            }
            else
            {
                Debug.LogWarning("[Symphony] Chord card added but no NoteSlotSystem found!");
            }
        }
    }
}
