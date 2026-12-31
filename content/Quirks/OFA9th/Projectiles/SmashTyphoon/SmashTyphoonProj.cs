using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace MyHeroMod.content.Quirks.OFA9th.Projectiles.SmashTyphoon
{
    public class SmashTyphoonProj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 7;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.aiStyle = 0;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.timeLeft = 45;
            Projectile.light = 0.4f;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 40;
            Projectile.scale = 2.0f;
        }

        public override void AI()
        {
            
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                SpawnBurstRing(24, 6f, 12f, 2.2f);
            }

            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.velocity *= 0.94f;

          
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Projectile.type])
                {
                    Projectile.frame = 0;
                }
            }

            if (Projectile.timeLeft < 15)
            {
                Projectile.alpha = Math.Min(255, Projectile.alpha + 15);
            }

            if (Main.netMode != NetmodeID.Server)
            {
                SpawnTyphoonParticles();
            }
        }

        private void SpawnTyphoonParticles()
        {
            float radius = Math.Max(20f, Projectile.width * 0.45f);
            float baseAngle = Projectile.timeLeft * 0.15f; // Was 0.45f (slower orbit)

            for (int i = 0; i < 2; i++)
            {
                float angle = baseAngle + (MathHelper.Pi * i);
                Vector2 offset = new Vector2(radius, 0f).RotatedBy(angle);
                Vector2 tangent = offset.SafeNormalize(Vector2.Zero).RotatedBy(MathHelper.PiOver2) * 1.8f; // Was 5.5f

                int dustType = i == 0 ? DustID.Cloud : DustID.Smoke;
                Dust swirl = Dust.NewDustPerfect(
                    Projectile.Center + offset,
                    dustType,
                    tangent + Projectile.velocity * 0.1f,
                    100,
                    Color.White,
                    Main.rand.NextFloat(1.6f, 2.4f)
                );
                swirl.noGravity = true;
            }

            if (Main.rand.NextBool(2))
            {
                Vector2 randOffset = Main.rand.NextVector2Circular(radius * 0.7f, radius * 0.7f);
                Vector2 outward = randOffset.SafeNormalize(Vector2.UnitX) * Main.rand.NextFloat(0.6f, 1.8f); // Was 2f, 5f

                Dust wisp = Dust.NewDustPerfect(
                    Projectile.Center + randOffset,
                    DustID.WhiteTorch,
                    outward + Projectile.velocity * 0.15f,
                    90,
                    Color.White,
                    Main.rand.NextFloat(1.2f, 1.8f)
                );
                wisp.noGravity = true;
            }

            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Cloud,
                    Projectile.velocity.X * 0.1f,
                    Projectile.velocity.Y * 0.1f,
                    120,
                    Color.WhiteSmoke,
                    Main.rand.NextFloat(1.5f, 2.2f)
                );
                d.noGravity = true;
            }
        }

        private void SpawnBurstRing(int count, float minSpeed, float maxSpeed, float scale)
        {
            if (Main.netMode == NetmodeID.Server)
                return;

            for (int i = 0; i < count; i++)
            {
                float angle = MathHelper.TwoPi * i / count;
                Vector2 dir = new Vector2(1f, 0f).RotatedBy(angle);
                float speed = Main.rand.NextFloat(minSpeed, maxSpeed);

                Dust ring = Dust.NewDustPerfect(
                    Projectile.Center,
                    i % 2 == 0 ? DustID.Cloud : DustID.Smoke,
                    dir * speed + Projectile.velocity * 0.2f,
                    100,
                    Color.White,
                    scale
                );
                ring.noGravity = true;
            }
        }

        public override void OnKill(int timeLeft)
        {
            SpawnBurstRing(20, 4f, 9f, 2.4f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            int frameHeight = texture.Height / Main.projFrames[Type];
            Rectangle sourceRect = new Rectangle(0, Projectile.frame * frameHeight, texture.Width, frameHeight);
            Vector2 origin = sourceRect.Size() / 2f;

            Color drawColor = lightColor * ((255 - Projectile.alpha) / 255f);

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                sourceRect,
                drawColor,
                Projectile.rotation,
                origin,
                Projectile.scale,
                SpriteEffects.None,
                0
            );

            return false;
        }
    }
}