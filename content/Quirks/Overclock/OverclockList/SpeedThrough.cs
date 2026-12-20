using Microsoft.Xna.Framework;
using MyHeroMod.content;
using MyHeroMod.content.Buffs.Engine;
using MyHeroMod.content.Buffs.Overclock;
using MyHeroMod.content.Quirks.Overclock;
using MyHeroMod.content.Quirks.Overclock.Projectiles;
using MyHeroMod.content.System;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

public class SpeedThroughSkill : QuirkBaseSkill
{
    public override string Name => "Speed Through";
    public override string Description => "Dash with your jets, headbutting forward";
    public override string IconPath => "MyHeroMod/Assets/SkillIcons/Overclock/OverclockStrikeIcon";
    public override string Category => "Overclock";

    public override int BaseCooldown => 120;

    public override QuirkType RequiredQuirk => QuirkType.Overclock;
    public override QuirkStage RequiredStage => QuirkStage.Initial;
    public override bool IsDefaultSkill => false;

    public override void OnUse(Player player)
    {
        
        if (player.HasBuff(ModContent.BuffType<OverclockBuff>()))
        {
            var transPlayer = player.GetModPlayer<TransformationPlayer>();
            var clockPlayer = player.GetModPlayer<OverclockPlayer>();
            clockPlayer.currentBreath -= 20;

            int MaxDamage = transPlayer.CurrentStage switch
            {
                QuirkStage.Initial => 130,
                QuirkStage.Adequation => 350,
                QuirkStage.Intermediate => 500,
                QuirkStage.Advanced => 950,
                QuirkStage.Final => 2200,
                _ => 130
            };

            var extraDamage = 0;
            //if (jetPlayer.isIronSolesOn)
            //{
            //    extraDamage = 50;
            //}

            var DamageMultiplier = 1f;
            var attackName = "Speed Through!";

            int FinalDamage = (int)(MaxDamage * DamageMultiplier) + extraDamage;

            CombatText.NewText(player.getRect(), Color.Cyan, attackName);


            Vector2 dashDirection = Main.MouseWorld - player.Center;
            if (dashDirection != Vector2.Zero)
            {
                dashDirection.Normalize();
            }

            Vector2 dashVelocity = dashDirection * 55f;

            Projectile.NewProjectile(
                player.GetSource_FromThis(),
                player.Center,
                dashVelocity,
                ModContent.ProjectileType<SpeedThroughProj>(),
                FinalDamage,
                10f,
                player.whoAmI
            );



            SoundEngine.PlaySound(new SoundStyle("MyHeroMod/Assets/Sounds/SteamSoundEffect") with { Volume = 0.5f }, player.position);
            SoundEngine.PlaySound(new SoundStyle("MyHeroMod/Assets/Sounds/OverclockStrikeSoundEffect") with { Volume = 0.9f }, player.position);

            int bulletSound = Main.rand.Next(1, 5);
            string bulletSoundPath = $"MyHeroMod/Assets/Sounds/BulletPass{bulletSound}";


            SoundEngine.PlaySound(new SoundStyle(bulletSoundPath) with { Volume = 0.5f }, player.position);
        }
        else
        {

        }

      
    }
}