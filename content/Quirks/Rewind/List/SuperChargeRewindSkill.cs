using Microsoft.Xna.Framework;
using MyHeroMod.content;
using MyHeroMod.content.Buffs.Rewind;
using MyHeroMod.content.Quirks.Rewind;
using MyHeroMod.content.Quirks.Rewind.Projectiles;
using MyHeroMod.content.System;
using Terraria;
using Terraria.ModLoader;

public class SuperChargeRewindSkill : QuirkBaseSkill
{
    public override string Name => "Super Rewind";
    public override string Description => "Start rewinding the damage of a person you touch";

    public override string IconPath => "MyHeroMod/Assets/SkillIcons/Rewind/SuperRewindIcon";

    public override string Category => "Rewind";
    public override int BaseCooldown => 5000;
    public override QuirkType RequiredQuirk => QuirkType.Rewind;
    public override QuirkStage RequiredStage => QuirkStage.Intermediate;
    public override bool IsDefaultSkill => false;

    public override void OnUse(Player player)
    {
        var rewindPlayer = player.GetModPlayer<RewindPlayer>();

        if (rewindPlayer.RewindCharge < rewindPlayer.MaxRewindCharge)
        {
            CombatText.NewText(player.getRect(), Color.Red, "Can only use with full meter!");
            return;
        }

        player.AddBuff(ModContent.BuffType<RewindCooldownBuff>(), 1200);
        rewindPlayer.isOnCooldown = true;
        rewindPlayer.RewindCharge = 0f;

        Vector2 velocity = (Main.MouseWorld - player.Center).SafeNormalize(Vector2.UnitX) * 15f;

        Projectile.NewProjectile(
            player.GetSource_FromThis(),
            player.Center,
            velocity,
            ModContent.ProjectileType<SuperChargeRewindProj>(),
            15,
            2f,
            player.whoAmI
        );
    }
}