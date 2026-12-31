using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MyHeroMod.content.Quirks.Hardening.Projectiles;
using MyHeroMod.content.Quirks.OFA9th.Projectiles.SmashTyphoon;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

namespace MyHeroMod.content.Quirks.OFA9th.Projectiles.DetroitSmash
{
    public class DetroitSmashAnimProj : ModProjectile
    {
        // public override string Texture => "MyHeroMod/content/Quirks/OFA9th/Projectiles/DetroitSmashAnimProj";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
        }

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 80;
            Projectile.aiStyle = 0;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 60;
            Projectile.light = 0.5f;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 80;
            Projectile.scale = 4.0f;
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer && Projectile.ai[0] == 1f)
            {
                int idx = Projectile.NewProjectile(
                    Projectile.GetSource_Death(),
                    Projectile.Center,
                    Projectile.velocity * 0.02f,
                    ModContent.ProjectileType<SmashTyphoonProj>(),
                    (int)(Projectile.damage * 0.5f),
                    Projectile.knockBack,
                    Projectile.owner
                );

                if (idx >= 0 && idx < Main.maxProjectiles)
                {
                    Projectile typhoon = Main.projectile[idx];
                    Vector2 oldCenter = typhoon.Center;
                    typhoon.scale = 6.0f;
                    typhoon.width = (int)(30 * typhoon.scale);
                    typhoon.height = (int)(30 * typhoon.scale);
                    typhoon.Center = oldCenter;
                }


                Main.instance.CameraModifiers.Add(new PunchCameraModifier(
                Projectile.Center,
                Main.rand.NextVector2CircularEdge(1f, 1f),
                8f,
                15f,
                20,
                1000f,
                "FullCowlingShake"
            ));
            }

            if (Main.netMode != NetmodeID.Server)
            {
                for (int i = 0; i < 10; i++)
                {
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Cloud, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 100, default, 2.0f);
                }
            }


        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();

            
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Projectile.type])
                {
                    Projectile.frame = 0;
                }
            }

            Projectile.alpha = Math.Min(255, Projectile.alpha + 25);
            if (Main.rand.NextBool(2))
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Cloud, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 100, default, 1.5f);
            }

            if (Projectile.scale < 6.0f)
            {
                Projectile.scale += 0.05f;
                Vector2 oldCenter = Projectile.Center;
                Projectile.width = (int)(40 * Projectile.scale);
                Projectile.height = (int)(80 * Projectile.scale);
                Projectile.Center = oldCenter;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            int frameHeight = texture.Height / Main.projFrames[Type];
            Rectangle sourceRect = new Rectangle(0, Projectile.frame * frameHeight, texture.Width, frameHeight);
            Vector2 origin = sourceRect.Size() / 2f;

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                sourceRect,
                lightColor,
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