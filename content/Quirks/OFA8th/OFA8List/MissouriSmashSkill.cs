using Microsoft.Xna.Framework;
using MyHeroMod.content;
using MyHeroMod.content.Buffs.Engine;
using MyHeroMod.content.Buffs.Overclock;
using MyHeroMod.content.Projectiles.DetroitSmash;
using MyHeroMod.content.Quirks.OFA8th;
using MyHeroMod.content.Quirks.OFA8th.Projectiles.MissouriSmash;
using MyHeroMod.content.Quirks.Overclock;
using MyHeroMod.content.Quirks.Overclock.Projectiles;
using MyHeroMod.content.System;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

public class MissouriSmashSkill : QuirkBaseSkill
{
    public override string Name => "Missouri Smash";

    public override string GetDisplayName(Player player)
    {

        var transPlayer = player.GetModPlayer<TransformationPlayer>();

        if (transPlayer.HasActiveQuirk(QuirkType.OneForAll8th))
        {
            if (transPlayer.CurrentStage >= QuirkStage.Intermediate)
            {
                return "Missouri Smash";
            }
            return "Karate Chop";
        }
        else
        {
            return "Missouri Smash";
        }

    }
    public override string Description => "Dash a short Distance and deliver a close ranged smash";
    public override string IconPath => "MyHeroMod/Assets/SkillIcons/Overclock/OverclockStrikeIcon";
    public override string Category => "OneForAll8th";

    public override int BaseCooldown => 120;

    public override QuirkType RequiredQuirk => QuirkType.OneForAll8th;
    public override QuirkStage RequiredStage => QuirkStage.Intermediate;
    public override bool IsDefaultSkill => false;

    public override void OnUse(Player player)
    {

       
            var transPlayer = player.GetModPlayer<TransformationPlayer>();     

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
            //var attackName = "Speed Through!";

            int FinalDamage = (int)(MaxDamage * DamageMultiplier) + extraDamage;

        //CombatText.NewText(player.getRect(), Color.Cyan, attackName);
        var onomatopoeiaType = ModContent.ProjectileType<AllMightMissouriOnomatopoeia>();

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
                ModContent.ProjectileType<MissouriSmashProj>(),
                FinalDamage,
                10f,
                player.whoAmI
            );



            SoundEngine.PlaySound(new SoundStyle("MyHeroMod/Assets/Sounds/smash2") with { Volume = 0.8f }, player.position);

            int bulletSound = Main.rand.Next(1, 5);
            string bulletSoundPath = $"MyHeroMod/Assets/Sounds/BulletPass{bulletSound}";


            SoundEngine.PlaySound(new SoundStyle(bulletSoundPath) with { Volume = 0.5f }, player.position);
        var ofaPlayer = player.GetModPlayer<OneForAll8thPlayer>();
        ofaPlayer.DrainEmbers(0.05f);
    }



   }
