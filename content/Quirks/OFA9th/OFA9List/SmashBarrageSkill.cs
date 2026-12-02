using KhacesCore.Content.System;
using Microsoft.Xna.Framework;
using MyHeroMod.content;
using MyHeroMod.content.Buffs.Gearshift;
using MyHeroMod.content.Projectiles;
using MyHeroMod.content.Quirks.AllForOne;
using MyHeroMod.content.Quirks.OFA8th;
using MyHeroMod.content.Quirks.OFA9th;
using MyHeroMod.content.Quirks.OFA9th.Projectiles.DetroitSmash;
using MyHeroMod.content.Quirks.OFA9th.Projectiles.SmashBarrage;
using MyHeroMod.content.System;
using Terraria;
using Terraria.ModLoader;

namespace MyHeroMod.content.Quirks.OFA9th.Skills
{
    public class SmashBarrageSkill : QuirkBaseSkill
    {
        public override string Name => "Smash Barrage";
        public override string Description => "Smash Barrage";
        public override string IconPath => "MyHeroMod/Assets/SkillIcons/OFA9th/DetroitSmashIcon";

        public override int BaseCooldown => 20;
        public override string Category => "OneForAll9th";

        public override QuirkType RequiredQuirk => QuirkType.Quirkless;
        public override QuirkStage RequiredStage => QuirkStage.Intermediate;
        public override bool IsDefaultSkill => false;


        public override bool CheckUnlock(TransformationPlayer player)
        {
            if (player.HasActiveQuirk(QuirkType.OneForAll9th))
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        public override void OnUse(Player player)
        {
            var ofaPlayer = player.GetModPlayer<OneForAll9thPlayer>();
            if (ofaPlayer.percentage >= 20)
            {
                int type = ModContent.ProjectileType<SmashBarrageControllerProj>();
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
            }
        }
    }
}