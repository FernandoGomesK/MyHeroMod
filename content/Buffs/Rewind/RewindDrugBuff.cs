using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace MyHeroMod.content.Buffs.Rewind
{
    public class RewindDrugBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = true; 
        }

        public override void Update(Player player, ref int buffIndex)
        {
            
            player.lifeRegen += 60;

         
            if (player.buffTime[buffIndex] == 1 && !player.dead)
            {
               
                var reason = PlayerDeathReason.ByCustomReason(
                Terraria.Localization.NetworkText.FromKey("Mods.MyHeroMod.DeathMessage", player.name));
                player.KillMe(reason, 99999, 0);
            }

            if (Main.rand.NextBool(5))
            {
                Dust dust = Dust.NewDustDirect(player.position, player.width, player.height, DustID.Torch, 0f, 0f, 100, Color.LightYellow, 3.0f);
                dust.noGravity = true;
                dust.velocity *= 1f;
            }
        }
    }
}