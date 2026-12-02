using KhacesCore.Content.System.Interfaces;
using Microsoft.Xna.Framework;
using MyHeroMod.content.Buffs.Fajin;
using MyHeroMod.content.Buffs.Gearshift;
using MyHeroMod.content.Quirks.OFA9th.Projectiles.SmashBarrage;
using MyHeroMod.content.System;
using MyHeroMod.content.System.Interfaces;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;


namespace MyHeroMod.content.Quirks.OFA9th
{
    // ========================================= Visuals ===============================================================================
    public partial class OneForAll9thPlayer: ModPlayer, IQuirkResetter, IDashModifier
    {

        private void HandleFullCowlingEffects()
        {
            Lighting.AddLight(Player.Center, Color.Green.ToVector3() * 1.5f);
            ElectricSoundTimer++;

            if (ElectricSoundTimer >= 900 + Main.rand.Next(-120, 120))
            {
                SoundEngine.PlaySound(new SoundStyle("MyHeroMod/Assets/Sounds/FullCowlingAura") with { Volume = 0.2f }, Player.position);
                ElectricSoundTimer = 0;
                Dust.NewDust(Player.position, Player.width, Player.height, DustID.Electric, 0, 0, 100, default, 0.5f);
            }
        }


        public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
        {
            if (Player.HasBuff(ModContent.BuffType<FaJinBuff>()))
            {
                drawInfo.colorArmorLegs = Color.Red;
            }
            if (Player.HasBuff(ModContent.BuffType<GearshiftBuff>()))
            {
                drawInfo.colorArmorBody = Color.LightBlue;
                drawInfo.colorArmorHead = Color.LightBlue;
                drawInfo.colorArmorLegs = Color.LightBlue;

                Player.armorEffectDrawShadow = true;
            }
            if (Player.ownedProjectileCounts[ModContent.ProjectileType<PunchBarrageOraProj>()] > 0)
            {
                drawInfo.hideCompositeShoulders = true;
                drawInfo.armGlowColor = Color.Transparent;
            }
        }

        public override void HideDrawLayers(PlayerDrawSet drawInfo)
        {
            if (Player.ownedProjectileCounts[ModContent.ProjectileType<PunchBarrageOraProj>()] > 0)
            {
                PlayerDrawLayers.ArmOverItem.Hide();
                PlayerDrawLayers.OffhandAcc.Hide();
                PlayerDrawLayers.HandOnAcc.Hide();
            }
        }
    }
}