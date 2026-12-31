using KhacesCore.Content.System;
using Microsoft.Xna.Framework;
using MyHeroMod.content;
using MyHeroMod.content.Buffs.Gearshift;
using MyHeroMod.content.Buffs.OFA9;
using MyHeroMod.content.Projectiles;
using MyHeroMod.content.Projectiles.DetroitSmash;
using MyHeroMod.content.Quirks.OFA9th.Projectiles.DetroitSmash;
using MyHeroMod.content.System;
using Terraria;
using Terraria.ModLoader;

namespace MyHeroMod.content.Quirks.OFA9th.Skills 
{
    public class DetroitSmashSkill : QuirkBaseSkill
    {
        public override string Name => "Detroit Smash";

        public override string GetDisplayName(Player player)
        {

            var transPlayer = player.GetModPlayer<TransformationPlayer>();

            if (transPlayer.HasActiveQuirk(QuirkType.OneForAll8th))
            {
                if (transPlayer.CurrentStage >= QuirkStage.Intermediate)
                {
                    return "Detroit Smashl";
                }
                return "Super Punch";
            }
            else
            {
                return "Detroit Smash";
            }
            
        }
        public override string Description => "if under 20%, Dash forwards and punch with all strenght, otherwise deal a high damage punch and push wind forward";
        public override bool IsAccessibleWithBuff => true;
        public override int AccessibleWithBuffId => ModContent.BuffType<FullDekuArmorBuff>();
        public override string IconPath => "MyHeroMod/Assets/SkillIcons/OFA9th/DetroitSmashIcon";

        public override int BaseCooldown => 900;
        public override string Category
        {
            get
            {
                Player player = Main.LocalPlayer;
                var transPlayer = player.GetModPlayer<TransformationPlayer>();

                if (transPlayer.HasActiveQuirk(QuirkType.OneForAll8th))
                {
                    return "OneForAll8th";

                }
                else if (transPlayer.HasActiveQuirk(QuirkType.OneForAll9th))
                {
                    return "OneForAll9th";
                }
                else
                {
                    return "OneForAll8th";
                }
            }
        }

        public override QuirkType RequiredQuirk => QuirkType.Quirkless;
        public override QuirkStage RequiredStage => QuirkStage.Initial;
        public override bool IsDefaultSkill => false;


        public override bool CheckUnlock(TransformationPlayer player)
        {
            if (player.HasActiveQuirk(QuirkType.OneForAll9th) || player.HasActiveQuirk(QuirkType.OneForAll8th))
                return true;

            if (IsAccessibleWithBuff && player.Player.HasBuff(AccessibleWithBuffId))
                return true;

            return false;
        }


        public override void OnUse(Player player)
        {
            var transPlayer = player.GetModPlayer<TransformationPlayer>();
            int type = ModContent.ProjectileType<ChargeDetroitProj>();
            if (player.ownedProjectileCounts[type] > 0)
                return;

            Projectile.NewProjectile(
                player.GetSource_FromThis(),
                player.Center,
                Vector2.Zero,
                type,
                0,
                0f,
                player.whoAmI
            );

            int onomatopoeiaType;
            if (transPlayer.HasActiveQuirk(QuirkType.OneForAll9th))
            {
                onomatopoeiaType = player.HasBuff(ModContent.BuffType<GearshiftBuff>())
                    ? ModContent.ProjectileType<GearDekuDetroitOnomatopoeia>()
                    : ModContent.ProjectileType<DekuDetroitOnomatopoeia>();
            }
            else if (transPlayer.HasActiveQuirk(QuirkType.OneForAll8th))
            {
                onomatopoeiaType = ModContent.ProjectileType<AllMightDetroitOnomatopoeia>();
            }
            else
            {

                onomatopoeiaType = ModContent.ProjectileType<DekuDetroitOnomatopoeia>();
            }

            int textIdx = Projectile.NewProjectile(
                player.GetSource_FromThis(),
                player.Center + new Vector2(0, -160f),
                Vector2.Zero,
                onomatopoeiaType,
                0,
                0f,
                player.whoAmI
            );

            if (textIdx >= 0 && textIdx < Main.maxProjectiles)
            {
                Main.projectile[textIdx].scale = 2.5f;
            }
        }
    }
}