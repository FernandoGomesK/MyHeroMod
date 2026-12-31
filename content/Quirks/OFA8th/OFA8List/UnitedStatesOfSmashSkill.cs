using Microsoft.Xna.Framework;
using MyHeroMod.content;
using MyHeroMod.content.Projectiles.DetroitSmash;
using MyHeroMod.content.Quirks.OFA8th.Projectiles.TexasSmash;
using MyHeroMod.content.Quirks.OFA8th.Projectiles.UnitedStatesOfSmash;
using MyHeroMod.content.System;
using Terraria;
using Terraria.ModLoader;

public class UnitedStatesOfSmashSkill : QuirkBaseSkill
{
    public override string Name => "United States of Smash";
    public override string Description => "Channel all your energy into a devastating smash attack";
    public override string IconPath => "MyHeroMod/Assets/SkillIcons/OFA8th/TexasSmashIcon";
    public override string Category => "OneForAll8th";

    public override int BaseCooldown => 1200;

    public override QuirkType RequiredQuirk => QuirkType.OneForAll8th;
    public override QuirkStage RequiredStage => QuirkStage.Advanced;
    public override bool IsDefaultSkill => false;

    public override void OnUse(Player player)
    {
        int type = ModContent.ProjectileType<ChargeUnitedStatesProj>();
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
        var onomatopoeiaType = ModContent.ProjectileType<UnitedOnomatopoeia>();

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