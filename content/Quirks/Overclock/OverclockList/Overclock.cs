using Terraria;
using Terraria.ModLoader;
using MyHeroMod.content.System;
using MyHeroMod.content;
using MyHeroMod.content.Quirks.Gearshift;
using Microsoft.Xna.Framework;
using Terraria.ID;
using MyHeroMod.content.Dusts;

using Terraria.Audio;
using MyHeroMod.content.Quirks.Overclock;
using MyHeroMod.content.Buffs.Overclock;

namespace MyHeroMod.content.Quirks.Overclock.OverclockList
{

    public class OverclockSkill : QuirkBaseSkill
    {
        public override string Name => "Overclock";
        public override string Description => "Speed up your brain for a limited time.";
        public override string IconPath => "MyHeroMod/Assets/SkillIcons/Overclock/OverclockIcon";
        public override string Category => "Overclock";

        public override bool IsAccessibleWithBuff => true;
        public override int AccessibleWithBuffId => ModContent.BuffType<ChromeSpineBuff>();
        public override int BaseCooldown => 60;
        public override QuirkType RequiredQuirk => QuirkType.Overclock;
        public override QuirkStage RequiredStage => QuirkStage.Initial;
        public override bool IsDefaultSkill => false;


        public override void OnUse(Player player)
        {
            var overclockPlayer = player.GetModPlayer<OverclockPlayer>();

            if (player.HasBuff(ModContent.BuffType<OverclockBuff>()))
            {
                player.ClearBuff(ModContent.BuffType<OverclockBuff>());
                overclockPlayer.isOverclockBuffActive = false;

            }
            else
            {

                var transformPlayer = player.GetModPlayer<TransformationPlayer>();


                player.AddBuff(ModContent.BuffType<OverclockBuff>(), 360000);
                Main.NewText("Overclock!", Color.Yellow);

                var ElectricityDust = ModContent.DustType<ElectricityDust>();
                SoundEngine.PlaySound(new SoundStyle("MyHeroMod/Assets/Sounds/whoosh") with { Volume = 1.0f }, player.position);
                SoundEngine.PlaySound(new SoundStyle("MyHeroMod/Assets/Sounds/OverclockStrikeSoundEffect") with { Volume = 0.8f }, player.position);


                for (int i = 0; i < 20; i++)
                {
                    Vector2 speed = Main.rand.NextVector2Circular(8f, 8f);
                    Dust.NewDust(player.position, player.width, player.height, ElectricityDust, speed.X, speed.Y, 0, Color.Yellow, 2f);
                }

                if (player.HasBuff(ModContent.BuffType<ChromeSpineBuff>()) || transformPlayer.CurrentVariant == QuirkVariant.Variant1)
                {
                    ImpactFrameSystem.Trigger(Color.White, false, "MyHeroMod/Assets/Effects/Overclock/Chrome8",
                   "MyHeroMod/Assets/Effects/Overclock/Chrome9");
                }

               

            }
        }
    }
}