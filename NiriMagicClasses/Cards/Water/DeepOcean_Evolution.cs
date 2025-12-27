using UnboundLib.Cards;
using UnityEngine;

namespace NiriMagicClasses.Cards.Water
{
    /// <summary>
    /// Water evolution card - Deep Ocean
    /// Transforms bullets into floating bubbles with random debuff effects
    /// </summary>
    public class DeepOcean_Evolution : EvolutionCardBase
    {
        protected override string GetTitle() => "Deep Ocean Power";
        protected override string GetDescription() => "Transform bullets into floating bubbles\nBlock to summon a dark shark\nUnlocks Deep Ocean class cards";

        protected override CardInfo.Rarity GetRarity()
        {
            return CardInfo.Rarity.Uncommon;
        }

        protected override CardManager.ElementType GetElementType() => CardManager.ElementType.Water;
        protected override CardManager.EvolutionType GetEvolution() => CardManager.EvolutionType.DeepOcean;

        protected override CardInfoStat[] GetStats()
        {
            return new CardInfoStat[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Bullet Size",
                    amount = "+100%",
                    simepleAmount = CardInfoStat.SimpleAmount.aHugeAmountOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Ammo",
                    amount = "+3",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Attack Speed",
                    amount = "+50%",
                    simepleAmount = CardInfoStat.SimpleAmount.aLotOf
                },
                new CardInfoStat
                {
                    positive = false,
                    stat = "Gravity",
                    amount = "Disabled",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat
                {
                    positive = false,
                    stat = "Bullet Decay",
                    amount = "-30%/sec",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "Dark Shark",
                    amount = "Summon on Block",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                }
            };
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);

            // Bullet modifications
            gun.projectileSize = 2f; // +100% size
            gun.attackSpeed = 0.67f; // +50% attack speed (lower value = faster)
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            base.OnAddCard(player, gun, gunAmmo, data, health, gravity, block, characterStats);

            // Add ammo
            gunAmmo.maxAmmo += 3;

            // Remove wet attack data if present
            var wetData = player.GetComponent<Effects.WetAttackData>();
            if (wetData != null)
            {
                UnityEngine.Object.Destroy(wetData);
            }

            // Add Deep Ocean attack data component
            var deepOceanData = player.gameObject.GetComponent<Effects.DeepOceanAttackData>();
            if (deepOceanData == null)
            {
                deepOceanData = player.gameObject.AddComponent<Effects.DeepOceanAttackData>();
            }

            // Enable basic bubble types (Normal, Freeze, Salt)
            deepOceanData.EnableBubbleType(Effects.BubbleType.Normal);
            deepOceanData.EnableBubbleType(Effects.BubbleType.Freeze);
            deepOceanData.EnableBubbleType(Effects.BubbleType.Salt);

            // Set bubble bullet color to blue-purple (Deep Ocean)
            Utils.BulletColorChanger.SetBulletColor(gun, new Color(0.5f, 0.3f, 1f)); // Blue-purple

            // Add dark shark summoning system
            var sharkSystem = player.gameObject.GetComponent<Effects.DarkSharkSystem>();
            if (sharkSystem == null)
            {
                sharkSystem = player.gameObject.AddComponent<Effects.DarkSharkSystem>();
            }

            // Hook projectile spawn to convert to bubble
            gun.ShootPojectileAction += (GameObject projectile) =>
            {
                var oceanData = player.GetComponent<Effects.DeepOceanAttackData>();
                if (oceanData != null)
                {
                    // Add bubble component
                    var bubble = projectile.AddComponent<Effects.BubbleBullet>();
                    bubble.Initialize(oceanData, player);
                }
            };
        }
    }
}
