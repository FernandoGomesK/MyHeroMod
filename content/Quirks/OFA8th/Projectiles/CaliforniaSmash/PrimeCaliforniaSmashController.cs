using Microsoft.Xna.Framework;
using MyHeroMod.content.Buffs.OFA8;
using MyHeroMod.content.Projectiles.DetroitSmash;
using MyHeroMod.content.Quirks.OFA8th.Projectiles.TexasSmash;
using MyHeroMod.content.Quirks.OFA9th.Projectiles.AirRingExplosion;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace MyHeroMod.content.Quirks.OFA8th.Projectiles.CaliforniaSmash
{
    public class PrimeCaliforniaSmashController : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = player.Center;
            player.heldProj = Projectile.whoAmI;

            // --- FASE 1: SUBIDA E GIRO (30 frames = 0.5 segundos) ---
            if (Projectile.ai[0] < 30)
            {
                Projectile.ai[0]++;

                player.velocity.Y = Projectile.ai[0] < 15 ? -15f : -6f;

                player.fullRotationOrigin = player.Size / 2f;
                player.fullRotation = Projectile.ai[0] * 0.45f * player.direction;

                if (Main.netMode != NetmodeID.Server)
                {
                    SpawnSpinParticles(player, Projectile.ai[0]);
                }
            }
            // --- FASE 2: DISPARO (Frame 30) ---
            else
            {
                var ofa8Player = player.GetModPlayer<OneForAll8thPlayer>();

                int maxDamage = ofa8Player.CalculateStageDamage(50, 50, 110, 250, 700);
                float damageMultiplier = ofa8Player.GetStockFormMulti();
                if (damageMultiplier <= 0f)
                    damageMultiplier = 1f;

                int finalDamage = (int)player.GetTotalDamage(DamageClass.Melee).ApplyTo(maxDamage * damageMultiplier);

                float finalProjSpeed = ofa8Player.form switch
                {
                    1 => 40f,
                    2 => 60f,
                    _ => 30f
                };

                Vector2 direction = (Main.MouseWorld - player.Center).SafeNormalize(Vector2.UnitX * player.direction);
                Vector2 velocity = direction * finalProjSpeed;
                Vector2 baseSpawnLocation = player.Center + (direction * 90f);

                if (Projectile.owner == Main.myPlayer)
                {
                    Projectile.NewProjectile(
                        player.GetSource_FromThis(),
                        baseSpawnLocation,
                        velocity,
                        ModContent.ProjectileType<PrimeTexasSmashProj>(),
                        finalDamage,
                        2f,
                        player.whoAmI
                    );

                    // Integrated Air Ring from Texas Smash
                    Projectile.NewProjectile(
                        player.GetSource_FromThis(),
                        baseSpawnLocation,
                        direction * 1f,
                        ModContent.ProjectileType<AirRingShotProj>(),
                        0,
                        0f,
                        player.whoAmI
                    );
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

                player.fullRotation = 0f;
                Projectile.Kill();
            }
        }

        private void SpawnSpinParticles(Player player, float timer)
        {
            float baseAngle = timer * 0.6f * player.direction;

            for (int i = 0; i < 2; i++)
            {
                float angle = baseAngle + (MathHelper.Pi * i);
                Vector2 offset = new Vector2(42f, 0f).RotatedBy(angle);
                Vector2 tangent = offset.SafeNormalize(Vector2.Zero).RotatedBy(MathHelper.PiOver2 * player.direction) * 4f;

                Dust spiral = Dust.NewDustPerfect(
                    player.Center + offset,
                    i == 0 ? DustID.GoldFlame : DustID.WhiteTorch,
                    tangent,
                    80,
                    i == 0 ? Color.Gold : Color.White,
                    2.0f
                );
                spiral.noGravity = true;
            }

            if (Main.rand.NextBool(2))
            {
                Dust smoke = Dust.NewDustDirect(
                    player.position,
                    player.width,
                    player.height,
                    DustID.Smoke,
                    Main.rand.NextFloat(-1.5f, 1.5f),
                    Main.rand.NextFloat(2f, 4f),
                    100,
                    Color.WhiteSmoke,
                    2.2f
                );
                smoke.noGravity = true;
            }
        }

        public override void OnKill(int timeLeft)
        {
            Player player = Main.player[Projectile.owner];
            player.fullRotation = 0f;

            SoundEngine.PlaySound(SoundID.Item62, Projectile.position);

            if (Main.netMode != NetmodeID.Server)
            {
                for (int i = 0; i < 36; i++)
                {
                    float angle = MathHelper.TwoPi * i / 36f;
                    Vector2 dir = new Vector2(1f, 0f).RotatedBy(angle);

                    Dust ring = Dust.NewDustPerfect(
                        player.Center,
                        DustID.GoldFlame,
                        dir * Main.rand.NextFloat(6f, 10f),
                        80,
                        Color.Gold,
                        2.4f
                    );
                    ring.noGravity = true;
                }
            }
        }
    }
}