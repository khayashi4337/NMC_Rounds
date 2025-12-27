using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Water
{
    /// <summary>
    /// Water evolution card - Symphony
    /// Musical note system with 3 slots and 2 note types (W and Jump)
    /// </summary>
    public class Symphony_Evolution : EvolutionCardBase
    {
        protected override string GetTitle() => "Symphony Power";
        protected override string GetDescription() => "Play melodies with note slots\nW and Jump keys create notes\nUnlocks Symphony class cards";

        protected override CardInfo.Rarity GetRarity()
        {
            return CardInfo.Rarity.Uncommon;
        }

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Water;
        protected override CardManager.EvolutionType GetEvolution() => CardManager.EvolutionType.Symphony;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Note Slots",
                    amount = "3",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Note Types",
                    amount = "W, Jump",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Melody Effects",
                    amount = "18 Patterns",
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

            // Remove wet attack data if present
            var wetData = player.GetComponent<Effects.WetAttackData>();
            if (wetData != null)
            {
                UnityEngine.Object.Destroy(wetData);
            }

            // Add note slot system
            var noteSystem = player.gameObject.GetComponent<Effects.NoteSlotSystem>();
            if (noteSystem == null)
            {
                noteSystem = player.gameObject.AddComponent<Effects.NoteSlotSystem>();
            }

            // Set bullet color to cyan (Siren/Symphony)
            Utils.BulletColorChanger.SetBulletColor(gun, new Color(0.5f, 0.8f, 1f)); // Cyan
        }
    }
}
