using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using MyHeroMod.content.Quirks.OFA8th.Projectiles.UnitedStatesOfSmash;


namespace MyHeroMod.content.Quirks.OFA8th.Projectiles.UnitedStatesOfSmash
{
    public class OneForAllUsersProj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 18;
        }

        public override void SetDefaults()
        {
            Projectile.width = 120;
            Projectile.height = 56;
            Projectile.aiStyle = 0;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 125; // Matches ChargeUnitedStatesProj ChannelTime (120) + small buffer
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            // Keep anchored to the player's chest
            Vector2 chestPos = player.Center + new Vector2(0f, -6f);
            Projectile.Center = chestPos;

            // Kill immediately if the player stops channeling United States of Smash
            int chargeType = ModContent.ProjectileType<ChargeUnitedStatesProj>();
            if (player.ownedProjectileCounts[chargeType] <= 0)
            {
                Projectile.Kill();
                return;
            }

            // 18 frames spread evenly across 120 ticks (~6-7 ticks per frame)
            int ticksPerFrame = 6;
            if (++Projectile.frameCounter >= ticksPerFrame)
            {
                Projectile.frameCounter = 0;
                if (Projectile.frame < Main.projFrames[Projectile.type] - 1)
                {
                    Projectile.frame++;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            int frameHeight = texture.Height / Main.projFrames[Type];
            Rectangle sourceRect = new Rectangle(0, Projectile.frame * frameHeight, texture.Width, frameHeight);

            bool facingLeft = player.direction == -1;
            SpriteEffects effects = facingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            
            Vector2 origin = new Vector2(facingLeft ? 0f : sourceRect.Width, sourceRect.Height / 2f);

            Color drawColor = Color.White * ((255 - Projectile.alpha) / 255f);

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                sourceRect,
                drawColor,
                Projectile.rotation,
                origin,
                Projectile.scale,
                effects,
                0
            );

            return false;
        }
    }
}