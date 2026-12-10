using KhacesCore.Content.System;
using Microsoft.Xna.Framework;
using MyHeroMod.content.Quirks.OFA9th.Projectiles.Smash1000000;
using MyHeroMod.content.Quirks.OFA9th.Projectiles.SmashBarrage;
using MyHeroMod.content.System;
using Terraria;
using Terraria.ModLoader;

namespace MyHeroMod.content.Quirks.OFA9th.Skills
{
    public class Detroit1000000SmashSkill : QuirkBaseSkill
    {
        public override string Name => "Detroit 1000000 Smash";
        public override string Description => "Propel air forward with a massive punch, or unleash a high-speed barrage";
        public override string IconPath => "MyHeroMod/Assets/SkillIcons/OFA9th/1000000SmashIcon";

        public override int BaseCooldown => 20;
        public override string Category => "OneForAll9th";
        public override QuirkType RequiredQuirk => QuirkType.OneForAll9th;
        public override QuirkStage RequiredStage => QuirkStage.Adequation;
        public override bool IsDefaultSkill => false;
            
        private bool IsBarrage(Player player)
        {
            if (player == null || !player.active)
                return false;

            var transPlayer = player.GetModPlayer<TransformationPlayer>();
            var ofaPlayer = player.GetModPlayer<OneForAll9thPlayer>();

            return transPlayer.CurrentStage >= QuirkStage.Intermediate && ofaPlayer.percentage >= 20;
        }

        public override string GetDisplayName(Player player)
        {
            return IsBarrage(player) ? "Smash Barrage" : "Detroit 1000000 Smash";
        }

        public override void OnUse(Player player)
        {
            if (IsBarrage(player))
            {
                int barrageType = ModContent.ProjectileType<SmashBarrageControllerProj>();
                if (player.ownedProjectileCounts[barrageType] > 0)
                    return;

                Projectile.NewProjectile(
                    player.GetSource_FromThis(),
                    player.Center,
                    Vector2.Zero,
                    barrageType,
                    0,
                    0f,
                    player.whoAmI
                );
            }
            else
            {
                Projectile.NewProjectile(
                    player.GetSource_FromThis(),
                    player.Center,
                    Vector2.Zero,
                    ModContent.ProjectileType<Charge1000000DetroitProj>(),
                    0,
                    0f,
                    player.whoAmI
                );
            }
        }
    }
}