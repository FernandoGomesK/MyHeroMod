using KhacesCore.Content.System.BaseProjectiles;
using Microsoft.Xna.Framework;
using MyHeroMod.content.Buffs.Gearshift;
using MyHeroMod.content.Buffs.OFA9;
using MyHeroMod.content.Projectiles;
using MyHeroMod.content.Quirks.OFA9th.Projectiles.AirRingExplosion;
using MyHeroMod.content.System;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

namespace MyHeroMod.content.Quirks.OFA9th.Projectiles.SmashBarrage
{
    public class SmashBarrageControllerProj : BaseChannelingProj
    {
        public override string Texture => "MyHeroMod/content/Quirks/Explosion/Projectiles/HowitzerImpact/HowitzerImpactProj";

        private bool wallSpawned;

        // 360 ticks = 6 seconds (210 ticks = 3.5 seconds with Gearshift)
        protected override int ChannelTime
        {
            get
            {
                if (Projectile.owner >= 0 && Projectile.owner < Main.maxPlayers)
                {
                    Player player = Main.player[Projectile.owner];
                    if (player.active && player.HasBuff(ModContent.BuffType<GearshiftBuff>()))
                        return 80;
                }
                return 120;
            }
        }

        protected override int TapThresholdTicks => 0;
        protected override float CancelCooldownRefundPercent => 0.5f;

        public override void AI()
        {
            base.AI();

            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
                return;

            // Slow movement slightly while channeling the barrage
            player.velocity *= 0.2f;

            Vector2 direction = player.DirectionTo(Main.MouseWorld);

            // Force the player to face the cursor
            player.ChangeDir(direction.X >= 0f ? 1 : -1);
            player.itemRotation = (direction * player.direction).ToRotation();

            var ofaPlayer = player.GetModPlayer<OneForAll9thPlayer>();
            bool hasFullCowling = player.HasBuff(ModContent.BuffType<FullCowlingBuff>());
            int oraType = ModContent.ProjectileType<PunchBarrageOraProj>();

            // Spawn PunchBarrageOraProj ONCE and let it loop on the player's body until the channel ends
            if (Main.myPlayer == Projectile.owner && player.ownedProjectileCounts[oraType] == 0)
            {
                int basePunchDamage = ofaPlayer.CalculateStageDamage(25, 65, 110, 200, 420);
                float mult = hasFullCowling ? ofaPlayer.GetFullCowlingMultiplier() : 1f;
                int finalPunchDamage = (int)player.GetTotalDamage(DamageClass.Melee).ApplyTo(basePunchDamage * mult);

                Projectile.NewProjectile(
                    player.GetSource_FromThis(),
                    player.MountedCenter,
                    direction,
                    oraType,
                    finalPunchDamage,
                    1.5f,
                    player.whoAmI
                );
            }

            // Spawn WallBarrageProj ONCE right when the coyote grace window activates (85% charge)
            if (Main.myPlayer == Projectile.owner && !wallSpawned && ChargeProgress >= CoyoteGraceThreshold)
            {
                wallSpawned = true;

                int baseWallFistDamage = ofaPlayer.CalculateStageDamage(40, 100, 175, 320, 680);
                float mult = hasFullCowling ? ofaPlayer.GetFullCowlingMultiplier() : 1f;
                int finalFistDamage = (int)player.GetTotalDamage(DamageClass.Melee).ApplyTo(baseWallFistDamage * mult);

                Projectile.NewProjectile(
                    player.GetSource_FromThis(),
                    player.Center + (direction * 75f),
                    direction * 2f,
                    ModContent.ProjectileType<WallBarrageProj>(),
                    finalFistDamage,
                    3f,
                    player.whoAmI
                );

                PunchCameraModifier shake = new PunchCameraModifier(player.Center, Main.rand.NextVector2CircularEdge(1f, 1f), 10f, 15f, 20, 1000f, "FullCowlingShake");
                Main.instance.CameraModifiers.Add(shake);

                ImpactFrameSystem.Trigger(Color.White, false,
                "MyHeroMod/Assets/Effects/SmashBarrage/SmashBarrage1",
                "MyHeroMod/Assets/Effects/SmashBarrage/SmashBarrage2",
                "MyHeroMod/Assets/Effects/SmashBarrage/SmashBarrage3",
                "MyHeroMod/Assets/Effects/SmashBarrage/SmashBarrage4",
                "MyHeroMod/Assets/Effects/SmashBarrage/SmashBarrage5"
            );
            }

            // Play rapid punch whoosh audio throughout the barrage
            int punchInterval = player.HasBuff(ModContent.BuffType<GearshiftBuff>()) ? 3 : 5;
            if ((int)Projectile.ai[0] % punchInterval == 0)
            {
                SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.45f, Pitch = Main.rand.NextFloat(0.1f, 0.45f) }, player.position);
            }
        }

        public override void SpawnChargingDust(Player player)
        {
            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustDirect(player.position, player.width, player.height, DustID.Electric, 0, 0, 100, Color.Green, 0.5f);
                d.noGravity = true;
                d.velocity *= 0.5f;
            }
        }

        public override void OnChargeComplete(Player player)
        {
            var ofaPlayer = player.GetModPlayer<OneForAll9thPlayer>();
            bool hasFullCowling = player.HasBuff(ModContent.BuffType<FullCowlingBuff>());

            int baseFinisherDamage = ofaPlayer.CalculateStageDamage(200, 500, 800, 1400, 3200);
            float mult = hasFullCowling ? ofaPlayer.GetFullCowlingMultiplier() : 1f;
            mult += ofaPlayer.ConsumeFaJin(out bool usedFaJin);

            int finisherDamage = (int)player.GetTotalDamage(DamageClass.Melee).ApplyTo(baseFinisherDamage * mult);

            Vector2 direction = player.DirectionTo(Main.MouseWorld);
            player.ChangeDir(direction.X >= 0f ? 1 : -1);

            Vector2 spawnPos = player.Center + (direction * 90f);

            //Projectile.NewProjectile(
            //    player.GetSource_FromThis(),
            //    spawnPos,
            //    direction * 1f,
            //    ModContent.ProjectileType<FinalDetroitSmashProj>(),
            //    finisherDamage,
            //    15f,
            //    player.whoAmI
            //);

            

            ImpactFrameSystem.ImpactTimer = 4;

            Main.instance.CameraModifiers.Add(new PunchCameraModifier(
                player.Center, Main.rand.NextVector2CircularEdge(1f, 1f), 20f, 25f, 30, 1500f, "FullCowlingShake"));

            SoundEngine.PlaySound(new SoundStyle("MyHeroMod/Assets/Sounds/smash2") with { Volume = 0.8f, Pitch = -0.2f }, player.position);

            if (!hasFullCowling)
            {
                ofaPlayer.ApplyRecoilDamage(0.65f);
            }

            
        }
    }
}