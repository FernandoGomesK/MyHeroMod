using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MyHeroMod.content.Quirks.OFA9th.Projectiles.AirRingExplosion;
using MyHeroMod.content.System;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

namespace MyHeroMod.content.Quirks.OFA9th.Projectiles.SmashBarrage
{
    public class WallBarrageProj : ModProjectile
    {
        private bool animationFinished;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 12;
        }

        public override void SetDefaults()
        {
            Projectile.width = 112;
            Projectile.height = 152;
            Projectile.scale = 2.5f;
            Projectile.aiStyle = 0;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.light = 1.0f;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 0;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }



            player.velocity *= 0.2f;

            // Follow cursor direction and stay anchored in front of the player
            Vector2 direction = player.DirectionTo(Main.MouseWorld);
            Projectile.velocity = direction;
            Projectile.rotation = direction.ToRotation();
            Projectile.Center = player.Center + (direction * 95f);

            // Emit strong glow only while the wall sprite is visible
            if (!animationFinished)
            {
                Lighting.AddLight(Projectile.Center, 0.4f, 1.0f, 0.7f);
            }

            // Play frames 1 -> 12 (indices 0 -> 11) once at normal speed (2 ticks per frame),
            // then on "frame 13" hide the sprite (alpha = 255) while keeping the spawner alive
            if (!animationFinished)
            {
                if (++Projectile.frameCounter >= 2)
                {
                    Projectile.frameCounter = 0;
                    if (Projectile.frame < Main.projFrames[Projectile.type] - 1)
                    {
                        Projectile.frame++;
                    }
                    else
                    {
                        animationFinished = true;
                        Projectile.alpha = 255;
                        Projectile.light = 0f;
                    }
                }
            }


            // Start shooting high-speed fists at frame 8 (index 7) across the 2.5x scaled height
            if (Main.myPlayer == Projectile.owner && (Projectile.frame >= 7 || animationFinished))
            {
                PunchCameraModifier shake = new PunchCameraModifier(player.Center, Main.rand.NextVector2CircularEdge(1f, 1f), 10f, 15f, 20, 1000f, "FullCowlingShake");
                Main.instance.CameraModifiers.Add(shake);

                Vector2 spawnPos = player.Center + (direction * 90f);

                Projectile.NewProjectile(
                player.GetSource_FromThis(),
                spawnPos,
                direction * 1.5f,
                ModContent.ProjectileType<AirRingShotProj>(),
                0,
                0f,
                player.whoAmI,
                ai0: 5.5f
               );

                Vector2 perpDir = direction.RotatedBy(MathHelper.PiOver2);
                int fistsPerTick = player.HasBuff(ModContent.BuffType<Buffs.Gearshift.GearshiftBuff>()) ? 2 : 1;

                for (int i = 0; i < fistsPerTick; i++)
                {
                    float heightOffset = Main.rand.NextFloat(-150f, 150f);
                    Vector2 fistSpawnPos = Projectile.Center + (perpDir * heightOffset);
                    Vector2 fistVel = direction * Main.rand.NextFloat(32f, 42f);

                    Projectile.NewProjectile(
                        Projectile.GetSource_FromThis(),
                        fistSpawnPos,
                        fistVel,
                        ModContent.ProjectileType<SmashBarrageFistProj>(),
                        Projectile.damage,
                        Projectile.knockBack,
                        Projectile.owner
                    );
                }

                if (Projectile.timeLeft % 4 == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.55f, Pitch = Main.rand.NextFloat(0.25f, 0.6f) }, Projectile.Center);
                }
            }

            if (!animationFinished && Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Electric, direction.X * 1.5f, direction.Y * 1.5f, 100, default, 1.5f);
                d.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (animationFinished || Projectile.alpha >= 255)
                return false;

            Texture2D texture = TextureAssets.Projectile[Type].Value;

            int frameHeight = texture.Height / Main.projFrames[Type];
            Rectangle sourceRect = new Rectangle(0, Projectile.frame * frameHeight, texture.Width, frameHeight);
            Vector2 origin = sourceRect.Size() / 2f;

            SpriteEffects spriteEffects = Projectile.velocity.X < 0f
                ? SpriteEffects.FlipVertically
                : SpriteEffects.None;

            // Fullbright glow while visible (ignores dark ambient lightColor)
            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                sourceRect,
                Color.White * Projectile.Opacity,
                Projectile.rotation,
                origin,
                Projectile.scale,
                spriteEffects,
                0
            );

            return false;
        }
    }
}