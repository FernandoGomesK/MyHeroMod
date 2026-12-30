using Microsoft.Xna.Framework;
using MyHeroMod.content;
using MyHeroMod.content.Buffs.Rewind;
using MyHeroMod.content.Quirks.Rewind;
using MyHeroMod.content.Quirks.Rewind.Projectiles;
using MyHeroMod.content.System;
using Terraria;
using Terraria.ModLoader;

public class AreaRewindSkill : QuirkBaseSkill
{
    public override string Name => "Area Rewind";
    public override string Description => "Rewinds people in a surrounding area";
    public override string IconPath => "MyHeroMod/Assets/SkillIcons/Rewind/AreaRewindIcon";
    public override string Category => "Rewind";

    public override int BaseCooldown => 120;

    public override QuirkType RequiredQuirk => QuirkType.Rewind;
    public override QuirkStage RequiredStage => QuirkStage.Initial;
    public override bool IsDefaultSkill => false;

    public override void OnUse(Player player)
    {
        var rewindPlayer = player.GetModPlayer<RewindPlayer>();
        int projType = ModContent.ProjectileType<AreaRewindProj>();

    
        for (int i = 0; i < Main.maxProjectiles; i++)
        {
            Projectile p = Main.projectile[i];
            if (p.active && p.owner == player.whoAmI && p.type == projType)
            {
                p.Kill();
                return;
            }
        }

        if (rewindPlayer.RewindCharge <= 0f | player.HasBuff(ModContent.BuffType<RewindCooldownBuff>()))
            return;

        Projectile.NewProjectile(
            player.GetSource_FromThis(),
            player.Center,
            Vector2.Zero,
            projType,
            0,
            0f,
            player.whoAmI
        );
    }
}