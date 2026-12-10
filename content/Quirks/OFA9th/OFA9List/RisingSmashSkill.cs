using KhacesCore.Content.System;
using Microsoft.Xna.Framework;
using MyHeroMod.content.Quirks.OFA9th.Projectiles;
using MyHeroMod.content.System;
using Terraria;
using Terraria.ModLoader;

namespace MyHeroMod.content.Quirks.OFA9th.Skills
{
    public class RisingSmashSkill : QuirkBaseSkill
    {
        public override string Name => "Rising Smash";
        public override string Description => "Channel an overwhelming upward One For All smash";
        public override string IconPath => "MyHeroMod/Assets/SkillIcons/OFA9th/1000000SmashIcon";

        public override int BaseCooldown => 20;
        public override string Category => "OneForAll9th";
        public override QuirkType RequiredQuirk => QuirkType.OneForAll9th;
        public override QuirkStage RequiredStage => QuirkStage.Final;
        public override bool IsDefaultSkill => false;

        public override void OnUse(Player player)
        {
            Projectile.NewProjectile(
                player.GetSource_FromThis(),
                player.Center,
                Vector2.Zero,
                ModContent.ProjectileType<ChargeFinalSmashProj>(),
                0,
                0f,
                player.whoAmI
            );
        }
    }
}