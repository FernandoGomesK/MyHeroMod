using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MyHeroMod.content.Buffs.Rewind
{
    public class RewindBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            
            player.lifeRegen += 20;

         
            if (Main.rand.NextBool(4))
            {
                Vector2 offset = Main.rand.NextVector2Circular(player.width * 0.6f, player.height * 0.6f);
                Dust d = Dust.NewDustPerfect(player.Center + offset, DustID.GoldFlame, new Vector2(0f, -1f), 100, Color.LightGoldenrodYellow, 1.0f);
                d.noGravity = true;
            }
        }
    }
}