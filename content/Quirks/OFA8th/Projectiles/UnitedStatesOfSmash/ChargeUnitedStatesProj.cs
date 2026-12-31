using KhacesCore.Content.System.BaseProjectiles;
using Microsoft.Xna.Framework;
using MyHeroMod.content.Projectiles.DetroitSmash;
using MyHeroMod.content.Quirks.OFA8th.Projectiles.UnitedStatesOfSmash;
using MyHeroMod.content.Quirks.OFA9th.Projectiles.AirRingExplosion;
using MyHeroMod.content.Quirks.OFA9th.Projectiles.DetroitSmash;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Map;
using Terraria.ModLoader;

namespace MyHeroMod.content.Quirks.OFA8th.Projectiles.UnitedStatesOfSmash
{
    public class ChargeUnitedStatesProj : BaseChannelingProj
    {
        public override string Texture => "MyHeroMod/content/Quirks/Explosion/Projectiles/HowitzerImpact/HowitzerImpactProj";

        protected override int ChannelTime => 120;
        protected override int TapThresholdTicks => 10;
        protected override float TapCooldownRefundPercent => 0.4f;

        public override void AI()
        {
            base.AI();
            Player player = Main.player[Projectile.owner];

            if (player.active && !player.dead)
            {
                player.velocity *= 0.6f;
            }

            if (Projectile.ai[0] == 1)
            {
                SoundEngine.PlaySound(new SoundStyle("MyHeroMod/Assets/Sounds/FullCowlingActivationSound"), player.position);

                if (Projectile.owner == Main.myPlayer)
                {
                    Projectile.NewProjectile(
                        player.GetSource_FromThis(),
                        player.Center + new Vector2(0f, -6f),
                        Vector2.Zero,
                        ModContent.ProjectileType<OneForAllUsersProj>(),
                        0,
                        0f,
                        player.whoAmI
                    );
                }
            }

            if (Projectile.ai[0] == ChannelTime / 2 && Projectile.owner == Main.myPlayer)
            {
                int textIdx = Projectile.NewProjectile(
                    player.GetSource_FromThis(),
                    player.Center + new Vector2(0, -160f),
                    Vector2.Zero,
                    ModContent.ProjectileType<StatesOfOnomatopoeia>(),
                    0,
                    0f,
                    player.whoAmI
                );

                if (textIdx >= 0 && textIdx < Main.maxProjectiles)
                {
                    Main.projectile[textIdx].scale = 2.5f;
                }
            }
        }

        public override void SpawnChargingDust(Player player)
        {
            if (Main.netMode == NetmodeID.Server)
                return;

            float chargeProgress = MathHelper.Clamp(Projectile.ai[0] / ChannelTime, 0f, 1f);
            Vector2 backwardDir = -player.DirectionTo(Main.MouseWorld);

            
            if (Main.rand.NextBool(1 + (int)((1f - chargeProgress) * 2)))
            {
                Vector2 spread = backwardDir.RotatedByRandom(0.4f) * Main.rand.NextFloat(5f, 9f + chargeProgress * 6f);
                Dust wind = Dust.NewDustDirect(
                    player.position,
                    player.width,
                    player.height,
                    DustID.Smoke,
                    spread.X,
                    spread.Y,
                    100,
                    Color.White,
                    2.6f + chargeProgress * 1.2f
                );
                wind.noGravity = true;
            }

            
            int sparkCount = chargeProgress > 0.5f ? 2 : 1;
            for (int i = 0; i < sparkCount; i++)
            {
                Dust spark = Dust.NewDustDirect(
                    player.position,
                    player.width,
                    player.height,
                    chargeProgress > 0.65f ? DustID.Torch : DustID.GoldFlame,
                    backwardDir.X * 2.5f,
                    backwardDir.Y * 2.5f - 1.5f,
                    80,
                    Color.Gold,
                    1.8f + chargeProgress * 1.2f
                );
                spark.noGravity = true;
            }
        }

        public override void OnTapRelease(Player player)
        {
            
        }

        public override void OnChargeCancelled(Player player)
        {
            
        }

        public static void TriggerTexasSmash(Player player, Vector2 direction, float damageScale = 1f, bool singleTarget = false, NPC directTarget = null)
        {
            var ofaPlayer = player.GetModPlayer<OneForAll8thPlayer>();

            bool hurtPlayer = false;
            int maxDamage = ofaPlayer.CalculateStageDamage(50, 50, 110, 250, 700);

            float damageMultiplier = ofaPlayer.GetStockFormMulti();

            float rawFinalDamage = maxDamage * damageMultiplier * damageScale;
            int finalDamage = (int)player.GetTotalDamage(DamageClass.Melee).ApplyTo(rawFinalDamage);

            var onomatopoeiaType = ModContent.ProjectileType<EmberSmashOnomatopoeia>();

            int textIdx = Projectile.NewProjectile(
                player.GetSource_FromThis(),
                player.Center + new Vector2(0, -160f),
                Vector2.Zero,
                onomatopoeiaType,
                0,
                0f,
                player.whoAmI
            );

            if (textIdx >= 0 && textIdx < Main.maxProjectiles)
            {
                Main.projectile[textIdx].scale = 2.5f;
            }

            float finalProjSpeed = ofaPlayer.form switch
            {
                1 => 40f,
                2 => 60f,
                _ => 30f
            };

            Vector2 velocity = direction * finalProjSpeed;
            Vector2 effectVelocity = direction * 1f;

            Vector2 baseSpawnLocation = singleTarget && directTarget != null
                ? directTarget.Center
                : player.Center + (direction * 90f);

            int projIndex = Projectile.NewProjectile(
                player.GetSource_FromThis(),
                baseSpawnLocation,
                velocity,
                ModContent.ProjectileType<DetroitSmashAnimProj>(),
                finalDamage,
                2f,
                player.whoAmI,
                ai0: 1f
            );

            if (singleTarget && projIndex >= 0 && projIndex < Main.maxProjectiles)
            {
                Main.projectile[projIndex].penetrate = 1;
            }

            Projectile.NewProjectile(player.GetSource_FromThis(), baseSpawnLocation, velocity, ModContent.ProjectileType<PunchAttackProj>(), 0, 0f, player.whoAmI);
            Projectile.NewProjectile(player.GetSource_FromThis(), baseSpawnLocation, effectVelocity, ModContent.ProjectileType<AirRingShotProj>(), 0, 0f, player.whoAmI);
            SoundEngine.PlaySound(new SoundStyle("MyHeroMod/Assets/Sounds/smash2") with { Volume = 0.5f }, player.position);
            SoundEngine.PlaySound(SoundID.Item62 with { Volume = 0.8f, Pitch = -0.35f }, player.position);

            if (Main.netMode != NetmodeID.Server)
            {
                
                for (int i = 0; i < 45; i++)
                {
                    Vector2 burstDir = Main.rand.NextVector2CircularEdge(1f, 1f);
                    float speed = Main.rand.NextFloat(6f, 18f);
                    int dustType = i % 3 == 0 ? DustID.GoldFlame : (i % 3 == 1 ? DustID.Torch : DustID.SolarFlare);

                    Dust flame = Dust.NewDustPerfect(
                        player.Center,
                        dustType,
                        burstDir * speed,
                        80,
                        i % 2 == 0 ? Color.Gold : Color.OrangeRed,
                        Main.rand.NextFloat(2.5f, 4.0f)
                    );
                    flame.noGravity = true;
                }

          
                for (int i = 0; i < 36; i++)
                {
                    float angle = MathHelper.TwoPi * i / 36f;
                    Vector2 radial = direction.RotatedBy(angle);

                    Dust outerRing = Dust.NewDustPerfect(
                        baseSpawnLocation,
                        DustID.WhiteTorch,
                        radial * Main.rand.NextFloat(10f, 16f),
                        60,
                        Color.White,
                        2.8f
                    );
                    outerRing.noGravity = true;

                    Dust innerRing = Dust.NewDustPerfect(
                        baseSpawnLocation,
                        DustID.GoldFlame,
                        radial * Main.rand.NextFloat(5f, 10f),
                        60,
                        Color.Gold,
                        2.5f
                    );
                    innerRing.noGravity = true;
                }

                
                for (int i = 0; i < 40; i++)
                {
                    Vector2 coneDir = direction.RotatedByRandom(0.55f);
                    float speed = Main.rand.NextFloat(10f, 28f);

                    bool isEmber = Main.rand.NextBool(3);
                    Dust cone = Dust.NewDustPerfect(
                        baseSpawnLocation,
                        isEmber ? DustID.GoldFlame : DustID.Smoke,
                        coneDir * speed,
                        isEmber ? 80 : 110,
                        isEmber ? Color.Gold : Color.White,
                        Main.rand.NextFloat(2.4f, 4.2f)
                    );
                    cone.noGravity = true;
                }

               
                for (int i = 0; i < 20; i++)
                {
                    Vector2 backDir = (-direction).RotatedByRandom(0.6f) * Main.rand.NextFloat(6f, 14f);
                    Dust recoilSmoke = Dust.NewDustPerfect(
                        player.Center,
                        DustID.Smoke,
                        backDir,
                        120,
                        Color.WhiteSmoke,
                        Main.rand.NextFloat(2.8f, 4.0f)
                    );
                    recoilSmoke.noGravity = true;
                }
            }

            if (hurtPlayer)
            {
                ofaPlayer.ApplyRecoilDamage(0.15f);
            }

            float shakeIntensity = singleTarget ? 12f : 18f;
            Main.instance.CameraModifiers.Add(new PunchCameraModifier(
                player.Center, Main.rand.NextVector2CircularEdge(1f, 1f), shakeIntensity, 18f, 30, 1400f, "UnitedStatesSmashShake"));

            if (!ofaPlayer.isQuirkless)
            {
                ofaPlayer.isQuirkless = true;
                ofaPlayer.SetEmbers();
            }
            else
            {
                ofaPlayer.DrainEmbers(1f);
            }
        }

        public override void OnChargeComplete(Player player)
        {
            var ofa8Player = player.GetModPlayer<OneForAll8thPlayer>();
            Vector2 direction = player.DirectionTo(Main.MouseWorld);
            TriggerTexasSmash(player, direction);
            ofa8Player.ApplyRecoilDamage(0.10f);
        }
    }
}