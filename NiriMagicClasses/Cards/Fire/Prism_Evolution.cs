using UnboundLib.Cards;
using UnityEngine;
using NiriMagicClasses.Effects;

namespace NiriMagicClasses.Cards.Fire
{
    /// <summary>
    /// Fire evolution card - Prism
    /// Unlocks the Prism card pool and blocks Fire base cards
    /// Grants orbiting prisms that reflect bullets into rainbow beams
    /// </summary>
    public class Prism_Evolution : EvolutionCardBase
    {
        protected override string GetTitle() => "Prism Power";
        protected override string GetDescription() => "Gain orbiting prisms that reflect your bullets into rainbow beams\nUnlocks Prism class cards";

        protected override CardInfo.Rarity GetRarity()
        {
            return CardInfo.Rarity.Uncommon;
        }

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Fire;
        protected override CardManager.EvolutionType GetEvolution() => CardManager.EvolutionType.Prism;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Prism Orbitals",
                    amount = "3",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Rainbow Beams",
                    amount = "7% DMG",
                    simepleAmount = CardInfoStat.SimpleAmount.Some
                },
                new CardInfoStat
                {
                    positive = false,
                    stat = "Block Cooldown",
                    amount = "+0.25s",
                    simepleAmount = CardInfoStat.SimpleAmount.aLittleBitOf
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            // Add block cooldown debuff
            block.cdAdd += 0.25f;
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Add prism orbital system
            var orbital = player.gameObject.AddComponent<PrismOrbital>();
            orbital.prismCount = 3;
            orbital.baseOrbitRadius = 3.5f;
            orbital.orbitSpeed = 90f;

            // Set bullet color to whitish yellow (Prism)
            Utils.BulletColorChanger.SetBulletColor(gun, new Color(1f, 1f, 0.8f));
        }
    }
}
