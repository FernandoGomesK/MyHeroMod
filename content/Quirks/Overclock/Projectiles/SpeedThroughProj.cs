using Microsoft.Xna.Framework;
using MyHeroMod.content.Dusts;
using MyHeroMod.content.Quirks.IceAndFireQuirks.BaseIAFProjectiles;
using Terraria;
using Terraria.ModLoader;

namespace MyHeroMod.content.Quirks.Overclock.Projectiles
{
    public class SpeedThroughProj : BaseDashProj
    {
        protected override float DashSpeed => 22f;
        protected override int DashDuration => 10;
        protected override float HitboxThickness => 90f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Melee;
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            Player player = Main.player[Projectile.owner];
            Projectile.NewProjectile(
                source,
                player.Center,
                Vector2.Zero,
                ModContent.ProjectileType<RingLightProj>(),
                0,
                0f,
                player.whoAmI
            );

            int dustType = ModContent.DustType<ElectricityDust>();
            for (int i = 0; i < 12; i++)
            {
                Vector2 spawnOffset = Main.rand.NextVector2CircularEdge(35f, 45f);
                Vector2 dustSpawnPos = player.Center + spawnOffset;
                Vector2 dustVelocity = new Vector2(spawnOffset.X * 0.08f, -Main.rand.NextFloat(1f, 3f));

                Dust d = Dust.NewDustPerfect(dustSpawnPos, dustType, dustVelocity, 0, Color.Yellow, 1.3f);
                d.noGravity = true;
            }
        }

        protected override void SpawnDashVisuals(Player player)
        {
            int dustType = ModContent.DustType<ElectricityDust>();

            
            Vector2 trailOffset = Main.rand.NextVector2Circular(player.width * 0.6f, player.height * 0.6f);
            Dust trailDust = Dust.NewDustPerfect(player.Center + trailOffset, dustType, -player.velocity * 0.15f, 0, Color.Yellow, 1.2f);
            trailDust.noGravity = true;

            
            if (Projectile.ai[0] == 0)
            {
                for (int i = 0; i < 16; i++)
                {
                    Vector2 burstVel = Main.rand.NextVector2Circular(6f, 6f);
                    Dust d = Dust.NewDustPerfect(player.Center, dustType, burstVel, 0, Color.Yellow, 1.5f);
                    d.noGravity = true;
                }
            }
        }

        public override void AI()
        {
            base.AI();
            Lighting.AddLight(Projectile.Center, Color.Yellow.ToVector3() * 1.2f);
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner >= 0 && Projectile.owner < Main.maxPlayers)
            {
                Player player = Main.player[Projectile.owner];
                if (player.active && !player.dead)
                {
                    player.velocity *= 0.1f;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
        }
    }
}