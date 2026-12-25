using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.UI;
using Terraria.ModLoader;
using MyHeroMod.content.System;
using MyHeroMod.content.Quirks.Rewind;

namespace MyHeroMod.content.UI.RewindUI
{
    public class RewindUIState : UIState
    {
        public RewindBar rewindBar;

        public override void OnInitialize()
        {
            rewindBar = new RewindBar();

            rewindBar.Width.Set(48f, 0f);
            rewindBar.Height.Set(62f, 0f);

            Append(rewindBar);
        }
    }

    public class RewindBar : BaseDraggableBar
    {
        protected override void AutoPosition()
        {
            Player player = Main.LocalPlayer;
            var transPlayer = player.GetModPlayer<TransformationPlayer>();

            int uiSlot = 0;

            if (transPlayer.HasActiveQuirk(QuirkType.Engine))
            {
                uiSlot++;
            }

            Left.Set(Main.screenWidth - 355f, 0f);
            Top.Set(10f + (uiSlot * 76f), 0f);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            Player player = Main.LocalPlayer;
            var transPlayer = player.GetModPlayer<TransformationPlayer>();
            var rewindPlayer = player.GetModPlayer<RewindPlayer>();

            if (!transPlayer.HasActiveQuirk(QuirkType.Rewind))
                return;

            Texture2D barFrame = ModContent.Request<Texture2D>("MyHeroMod/Assets/UI/HornFrame").Value;
            Texture2D barFill = ModContent.Request<Texture2D>("MyHeroMod/Assets/UI/HornFill").Value;

            CalculatedStyle dimensions = GetDimensions();
            Vector2 drawPos = new Vector2(dimensions.X, dimensions.Y);

            float quotient = 0f;
            if (rewindPlayer.MaxRewindCharge > 0 && rewindPlayer.RewindCharge > 0)
            {
                quotient = (float)rewindPlayer.RewindCharge / rewindPlayer.MaxRewindCharge;
            }
            quotient = MathHelper.Clamp(quotient, 0f, 1f);

            spriteBatch.Draw(barFrame, drawPos, Color.White);

            int fillHeight = (int)(barFill.Height * quotient);
            int emptySpace = barFill.Height - fillHeight;

            Rectangle fillRect = new Rectangle(0, emptySpace, barFill.Width, fillHeight);
            Vector2 fillDrawPos = drawPos + new Vector2(0, emptySpace);

            spriteBatch.Draw(barFill, fillDrawPos, fillRect, Color.White);

            string text = $"{(int)rewindPlayer.RewindCharge} / {rewindPlayer.MaxRewindCharge}";
            Vector2 textPos = drawPos + new Vector2(barFrame.Width / 2f - 20f, barFrame.Height + 5f);
            Utils.DrawBorderString(spriteBatch, text, textPos, Color.Cyan, 0.8f);
        }
    }
}