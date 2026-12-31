using Microsoft.Xna.Framework;
using MyHeroMod.content;
using MyHeroMod.content.Projectiles.DetroitSmash;
using MyHeroMod.content.Quirks.OFA8th;
using MyHeroMod.content.Quirks.OFA8th.Projectiles.CaliforniaSmash;
using MyHeroMod.content.System;
using Terraria;
using Terraria.Audio;
using Terraria.Map;
using Terraria.ModLoader;

public class CaliforniaSmashSkill : QuirkBaseSkill
{
    public override string Name => "California Smash";

    public override string GetDisplayName(Player player)
    {

        var transPlayer = player.GetModPlayer<TransformationPlayer>();

        if (transPlayer.HasActiveQuirk(QuirkType.OneForAll8th))
        {
            if (transPlayer.CurrentStage >= QuirkStage.Intermediate)
            {
                return "California Smash";
            }
            return "Sommersault Punch";
        }
        else
        {
            return "California Smash";
        }

    }
    public override string Description => "Sommersault forward and propel air forward with massive strength";
    public override string IconPath => "MyHeroMod/Assets/SkillIcons/OFA8th/CaliforniaSmashIcon";

    public override string Category
    {
        get
        {
            var transPlayer = Main.LocalPlayer.GetModPlayer<TransformationPlayer>();
            return transPlayer.HasActiveQuirk(QuirkType.OneForAll9th) ? "OneForAll9th" : "OneForAll8th";
        }
    }

    public override int BaseCooldown => 120;
    public override QuirkType RequiredQuirk => QuirkType.OneForAll8th;
    public override QuirkStage RequiredStage => QuirkStage.Adequation;
    public override bool IsDefaultSkill => false;

    public override void OnUse(Player player)
    {
        int type = ModContent.ProjectileType<PrimeCaliforniaSmashController>();
        if (player.ownedProjectileCounts[type] > 0)
            return;

        var transPlayer = player.GetModPlayer<TransformationPlayer>();
        if (transPlayer.CurrentStage >= QuirkStage.Adequation)
        {
            var onomatopoeiaType = ModContent.ProjectileType<AllMightCaliforniaOnomatopoeia>();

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

        else
        {
            CombatText.NewText(player.getRect(), Color.White, "Roll Punch");
        }
            

        Projectile.NewProjectile(
            player.GetSource_FromThis(),
            player.Center,
            Vector2.Zero,
            type,
            0,
            10f,
            player.whoAmI
        );

        SoundEngine.PlaySound(new SoundStyle("MyHeroMod/Assets/Sounds/smash2") with { Volume = 0.5f }, player.position);
        var ofaPlayer = player.GetModPlayer<OneForAll8thPlayer>();
        ofaPlayer.DrainEmbers(0.08f);

        ofaPlayer.ApplyRecoilDamage(0.08f);
    }
}