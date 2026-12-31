using Microsoft.Xna.Framework;
using MyHeroMod.content.Projectiles.DetroitSmash;
using MyHeroMod.content.Quirks.Hardening.Projectiles;
using MyHeroMod.content.Quirks.IceAndFireQuirks.BaseIAFProjectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MyHeroMod.content.Quirks.OFA8th.Projectiles.MissouriSmash
{
    public class MissouriSmashProj : BaseDashProj
    {

        protected override float DashSpeed => 40f;
        protected override int DashDuration => 20;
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
                ModContent.ProjectileType<DashRingProj>(),
                0,
                0f,
                player.whoAmI
            );
        }

        protected override void SpawnDashVisuals(Player player)
        {

            int trailDust = Dust.NewDust(player.position, player.width, player.height, DustID.Ash, 0f, 0f, 100, default, 1.5f);
            Main.dust[trailDust].noGravity = true;
            Main.dust[trailDust].velocity *= 0.2f;


            if (Projectile.ai[0] == 0)
            {
                for (int i = 0; i < 20; i++)
                {
                    int d = Dust.NewDust(player.position, player.width, player.height, DustID.Stone, 0, 0, 100, default, 2f);
                    Main.dust[d].noGravity = true;
                    Main.dust[d].velocity *= 3f;
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
            Player player = Main.player[Projectile.owner];
            if (Projectile.owner >= 0 && Projectile.owner < Main.maxPlayers)
            {
                
                if (player.active && !player.dead)
                {
                    player.velocity *= 0.1f;
                }
            }

            var onomatopoeiaType = ModContent.ProjectileType<AllMightDetroitSmashOnomatopoeia>();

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
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {

            //target.AddBuff(BuffID.Frostburn, 180);
        }
    }
}