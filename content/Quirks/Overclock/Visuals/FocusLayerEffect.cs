using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using MyHeroMod.content.Quirks.Overclock;

namespace MyHeroMod.content.Quirks.Overclock.Visuals
{
    public class FocusLayerEffect : PlayerDrawLayer
    {
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.Head);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            if (drawInfo.drawPlayer == null || !drawInfo.drawPlayer.active || drawInfo.drawPlayer.dead)
                return false;

            if (!drawInfo.drawPlayer.TryGetModPlayer<OverclockPlayer>(out var overclockPlayer))
                return false;

            return overclockPlayer.VisualTimer > 0;
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            if (!drawInfo.drawPlayer.TryGetModPlayer<OverclockPlayer>(out var overclockPlayer))
                return;

            if (!ModContent.HasAsset("MyHeroMod/Assets/Effects/DangerSenseEffect"))
                return;

            Texture2D texture = ModContent.Request<Texture2D>("MyHeroMod/Assets/Effects/DangerSenseEffect").Value;

            
            int totalFrames = 8;
            int timer = overclockPlayer.VisualMaxTimer - overclockPlayer.VisualTimer;
            int frameDuration = overclockPlayer.VisualMaxTimer / totalFrames;

            if (frameDuration < 1) frameDuration = 1;

            int currentFrame = timer / frameDuration;
            if (currentFrame >= totalFrames) currentFrame = totalFrames - 1;

            
            int frameHeight = texture.Height / totalFrames;
            Rectangle sourceRectangle = new Rectangle(0, currentFrame * frameHeight, texture.Width, frameHeight);

            Vector2 drawPos = drawInfo.Center - Main.screenPosition;
            drawPos.Y -= 50f;
            drawPos.Y += drawInfo.drawPlayer.gfxOffY;

           
            Color drawColor = new Color(230, 200, 255);
            Lighting.AddLight(drawInfo.Center, drawColor.ToVector3() * 0.8f);

            DrawData drawData = new DrawData(
                texture,
                drawPos,
                sourceRectangle,
                drawColor,
                0f,
                new Vector2(texture.Width / 2f, frameHeight / 2f),
                1f,
                drawInfo.playerEffect,
                0
            );

            drawInfo.DrawDataCache.Add(drawData);
        }
    }
}