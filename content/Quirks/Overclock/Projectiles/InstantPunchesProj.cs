using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MyHeroMod.content.Dusts;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace MyHeroMod.content.Quirks.Overclock.Projectiles
{
    public class InstantPunchesProj : ModProjectile
    {

        //public override string Texture => "MyHeroMod/content/Quirks/Jet/Projectiles/TorinoChainProj";

        public override void SetStaticDefaults()
        {

            Main.projFrames[Projectile.type] = 7;
        }

        public override void SetDefaults()
        {
            Projectile.width = 150;
            Projectile.height = 150;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 40;
            Projectile.alpha = 150;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (player.dead || !player.active)
            {
                Projectile.Kill();
                return;
            }

            // --- ANIMATION LOGIC ---

            if (++Projectile.frameCounter >= 2)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 7)
                {
                    Projectile.frame = 0;
                }
            }

            // --- PLAYER LOCK & INVINCIBILITY ---
            player.Center = Projectile.Center;
            player.velocity = Vector2.Zero;
            player.immune = true;
            player.immuneTime = 5;
            player.controlUseItem = false;
            player.controlUseTile = false;
            player.AddBuff(BuffID.Invisibility, 2);

            if (Main.rand.NextBool(2))
            {
                Vector2 randomDustPos = Projectile.position + new Vector2(Main.rand.NextFloat(Projectile.width), Main.rand.NextFloat(Projectile.height));
                Dust dust = Dust.NewDustDirect(randomDustPos, 1, 1, DustID.Cloud, 0f, 0f, 100, Color.White, 1.2f);
                dust.velocity *= 0.5f;
                dust.noGravity = true;

                Lighting.AddLight(randomDustPos, 1f, 1f, 1f);
            }

            Lighting.AddLight(Projectile.Center, Color.Yellow.ToVector3() * 1.2f);
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            Player player = Main.player[Projectile.owner];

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
        //protected override void SpawnDashVisuals(Player player)
        //{
        //    int dustType = ModContent.DustType<ElectricityDust>();


        //    Vector2 trailOffset = Main.rand.NextVector2Circular(player.width * 0.6f, player.height * 0.6f);
        //    Dust trailDust = Dust.NewDustPerfect(player.Center + trailOffset, dustType, -player.velocity * 0.15f, 0, Color.Yellow, 1.2f);
        //    trailDust.noGravity = true;


        //    if (Projectile.ai[0] == 0)
        //    {
        //        for (int i = 0; i < 16; i++)
        //        {
        //            Vector2 burstVel = Main.rand.NextVector2Circular(6f, 6f);
        //            Dust d = Dust.NewDustPerfect(player.Center, dustType, burstVel, 0, Color.Yellow, 1.5f);
        //            d.noGravity = true;
        //        }
        //    }
        //}
        public override bool PreDraw(ref Color lightColor)
        {

            Texture2D magicPixel = TextureAssets.MagicPixel.Value;
            Rectangle bgRect = new Rectangle(
                (int)(Projectile.position.X - Main.screenPosition.X),
                (int)(Projectile.position.Y - Main.screenPosition.Y),
                Projectile.width,
                Projectile.height
            );

            Color bgColor = Color.Cyan * 0f;
            Vector2 bgScale = new Vector2(bgRect.Width, bgRect.Height);

            Main.EntitySpriteDraw(
                magicPixel,
                new Vector2(bgRect.X, bgRect.Y),
                null,
                bgColor,
                0f,
                Vector2.Zero,
                bgScale,
                SpriteEffects.None
            );

            Texture2D animTexture = TextureAssets.Projectile[Type].Value;


            int frameHeight = animTexture.Height / Main.projFrames[Projectile.type];

            Rectangle sourceRect = new Rectangle(0, Projectile.frame * frameHeight, animTexture.Width, frameHeight);


            Vector2 drawOrigin = new Vector2(animTexture.Width / 2f, frameHeight / 2f);

            SpriteEffects effects = Projectile.ai[0] == -1
    ? SpriteEffects.FlipHorizontally
    : SpriteEffects.None;

            Main.EntitySpriteDraw(
                animTexture,
                Projectile.Center - Main.screenPosition,
                sourceRect,
                Color.White,
                Projectile.rotation,
                drawOrigin,
                Projectile.scale,
                effects
            );

            return false;
        }
    }
}