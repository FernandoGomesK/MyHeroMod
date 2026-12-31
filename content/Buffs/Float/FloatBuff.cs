using MyHeroMod.content.Quirks.Float;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MyHeroMod.content.Buffs.Float
{
    public class FloatBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
            Main.debuff[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            var floatPlayer = player.GetModPlayer<FloatPlayer>();
            floatPlayer.isFloatActive = true;

            if (floatPlayer.isFloatActive && !player.mount.Active)
            {
                var transPlayer = player.GetModPlayer<TransformationPlayer>();
                float floatUpSpeed = transPlayer.CurrentStage switch
                {
                    QuirkStage.Initial => -1.5f,
                    QuirkStage.Adequation => -3f,
                    QuirkStage.Intermediate => -4f,
                    QuirkStage.Advanced => -5f,
                    QuirkStage.Final => -5.5f,
                    _ => -1.5f
                };

                float floatDownSpeed = transPlayer.CurrentStage switch
                {
                    QuirkStage.Initial => 3.5f,
                    QuirkStage.Adequation => 4f,
                    QuirkStage.Intermediate => 4.5f,
                    QuirkStage.Advanced => 5f,
                    QuirkStage.Final => 5.5f,
                    _ => 3.5f
                };

                if (player.controlJump || player.controlUp)
                {
                    player.velocity.Y = floatUpSpeed;
                    player.fallStart = (int)(player.position.Y / 16f);
                }
                else if (player.controlDown)
                {
                    player.velocity.Y = floatDownSpeed;
                }
                else if (player.velocity.Y > 0)
                {
                    player.velocity.Y *= 0.25f;
                }
            }

            if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2))
            {
                Dust dust = Dust.NewDustDirect(player.position, player.width, player.height, DustID.PinkTorch, 0f, 0f, 100, default, 3.0f);
                dust.noGravity = true;
                dust.velocity *= 1f;
            }
        }
    }
}