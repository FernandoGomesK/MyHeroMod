using Microsoft.Xna.Framework;
using MyHeroMod.content.Quirks.Rewind;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace MyHeroMod.content.Buffs.Rewind
{
    public class RewindCooldownBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {

            var rewindPlayer = player.GetModPlayer<RewindPlayer>();
            rewindPlayer.isOnCooldown = true;
        }
    }
}