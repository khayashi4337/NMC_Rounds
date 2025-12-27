using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Earth
{
    /// <summary>
    /// Gravity Evolution - Earth evolution card
    /// Unlocks Gravity class cards
    /// Allows gravity inversion with W key
    /// </summary>
    public class Gravity_Evolution : EvolutionCardBase
    {
        protected override string GetTitle() => "Gravity Power";
        protected override string GetDescription() => "Press W to toggle gravity\nAffects you and your bullets\nUnlocks Gravity class cards";

        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Earth;
        protected override CardManager.EvolutionType GetEvolution() => CardManager.EvolutionType.Gravity;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Gravity Control",
                    amount = "Toggle with W",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Jump Height",
                    amount = "+30%",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            // Increase jump height to help with gravity manipulation
            statModifiers.jump = 1.3f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Add gravity inversion system
            var gravitySystem = player.gameObject.GetComponent<Effects.GravityInversionSystem>();
            if (gravitySystem == null)
            {
                gravitySystem = player.gameObject.AddComponent<Effects.GravityInversionSystem>();
            }

            // Set bullet color to purple (Gravity)
            Utils.BulletColorChanger.SetBulletColor(gun, new Color(0.5f, 0f, 1f));
        }
    }
}
