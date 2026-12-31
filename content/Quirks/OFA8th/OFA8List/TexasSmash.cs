using Microsoft.Xna.Framework;
using MyHeroMod.content;
using MyHeroMod.content.Projectiles.DetroitSmash;
using MyHeroMod.content.Quirks.OFA8th.Projectiles.TexasSmash;
using MyHeroMod.content.System;
using Terraria;
using Terraria.ModLoader;

public class TexasSmashSkill : QuirkBaseSkill
{
    public override string Name => "Texas Smash";

    public override string GetDisplayName(Player player)
    {

        var transPlayer = player.GetModPlayer<TransformationPlayer>();

        if (transPlayer.HasActiveQuirk(QuirkType.OneForAll8th))
        {
            if (transPlayer.CurrentStage >= QuirkStage.Intermediate)
            {
                return "Texas Smash";
            }
            return "Air Punch";
        }
        else
        {
            return "Texas Smash";
        }

    }
    public override string Description => "Propel a mass of air forwards";
    public override string IconPath => "MyHeroMod/Assets/SkillIcons/OFA8th/TexasSmashIcon";
    public override string Category => "OneForAll8th";

    public override int BaseCooldown => 300;

    public override QuirkType RequiredQuirk => QuirkType.OneForAll8th;
    public override QuirkStage RequiredStage => QuirkStage.Adequation;
    public override bool IsDefaultSkill => false;

    public override void OnUse(Player player)
    {
        int type = ModContent.ProjectileType<ChargeTexasProj>();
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
        var onomatopoeiaType = ModContent.ProjectileType<AllMightTexasOnomatopoeia>();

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