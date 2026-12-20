using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Microsoft.Xna.Framework;
using MyHeroMod.content.System;
using KhacesCore.Content.System.Interfaces;
using MyHeroMod.content.System.Interfaces;
using MyHeroMod.content.Buffs.Overclock;
using Terraria.Audio;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace MyHeroMod.content.Quirks.Overclock
{
    public partial class OverclockPlayer : ModPlayer, IDashModifier, IQuirkResetter, IHeroDodgeModifier
    {
        
        public bool HasOverclockAccess(TransformationPlayer transPlayer) =>
            transPlayer.HasActiveQuirk(QuirkType.Overclock) || Player.HasBuff(ModContent.BuffType<ChromeSpineBuff>());

        public bool IsChromeVariant(TransformationPlayer transPlayer) =>
            transPlayer.CurrentVariant == QuirkVariant.Variant1 || Player.HasBuff(ModContent.BuffType<ChromeSpineBuff>());


        public int form = 0;
        public bool isOverclockBuffActive = false;
        public bool isOverclockFocusActive = false;
        public float dodgeChance = 0;


        public int maxBreath = 0;
        public float currentBreath = 90f;
        public float breathDrainRate = 1f;

        private int ElectricSoundTimer = 0;

        public int VisualTimer = 0;
        public int VisualMaxTimer = 8;

        public void TriggerVisual()
        {
            VisualTimer = VisualMaxTimer;
        }

        public Vector2[] oldPos = new Vector2[10];

        public void FullReset()
        {
            isOverclockBuffActive = false;
            isOverclockFocusActive = false;
            dodgeChance = 0;
            VisualTimer = 0;
        }

        public override void OnRespawn()
        {
            currentBreath = maxBreath;
            isOverclockBuffActive = false;
            isOverclockFocusActive = false;
            VisualTimer = 0;
        }

        public bool TryDodge(Player.HurtInfo info)
        {
            bool hasOverclock = Player.HasBuff(ModContent.BuffType<OverclockBuff>());
            bool hasFocus = Player.HasBuff(ModContent.BuffType<OverclockFocusBuff>());
            //Main.NewText($"[Overclock TryDodge] hasBuff={hasOverclock}, hasFocus={hasFocus}, dodgeChance={dodgeChance}");

            if (!hasOverclock || hasFocus)
                return false;

            if (Main.rand.NextFloat() < dodgeChance)
            {
                Player.SetImmuneTimeForAllTypes(80);
                SoundEngine.PlaySound(new SoundStyle("MyHeroMod/Assets/Sounds/OverclockDingSound") with { Volume = 2.0f }, Player.position);
                Player.AddBuff(ModContent.BuffType<OverclockFocusBuff>(), 220);
                isOverclockFocusActive = true;
                //Main.NewText("[Overclock TryDodge] DODGE SUCCEEDED!", Color.Yellow);
                TriggerVisual();
                return true;
            }
            

            return false;
        }

        public override void PreUpdate()
        {
            var transPlayer = Player.GetModPlayer<TransformationPlayer>();

            int baseBreath = transPlayer.CurrentStage switch
            {
                QuirkStage.Initial => 80,
                QuirkStage.Adequation => 100,
                QuirkStage.Intermediate => 150,
                QuirkStage.Advanced => 240,
                QuirkStage.Final => 300,
                _ => 90
            };

            int bonusBreath = 0;

            if (transPlayer.Nature == NatureType.HigherBrainPower)
            {
                bonusBreath = 50;
            }

            maxBreath = baseBreath + bonusBreath;

            if (currentBreath > maxBreath)
            {
                currentBreath = maxBreath;
            }


            if (isOverclockBuffActive)
            {
                for (int i = oldPos.Length - 1; i > 0; i--)
                {
                    oldPos[i] = oldPos[i - 1];
                }
                oldPos[0] = Player.position;
            }
            else
            {
                for (int i = 0; i < oldPos.Length; i++)
                {
                    oldPos[i] = Player.position;
                }
            }

            if (VisualTimer > 0)
            {
                VisualTimer--;
            }
        }

        public override void ResetEffects()
        {
            isOverclockBuffActive = false;
            isOverclockFocusActive = false;
            dodgeChance = 0f;

            var transPlayer = Player.GetModPlayer<TransformationPlayer>();
            breathDrainRate = transPlayer.Nature == NatureType.HigherBrainPower ? 0.66f : 1f;
        }

        public override void PostUpdateMiscEffects()
        {
            if (!isOverclockBuffActive)
                return;

            var transPlayer = Player.GetModPlayer<TransformationPlayer>();
            var palette = IsChromeVariant(transPlayer)
                ? AfterimagePalettes.Rainbow
                : AfterimagePalettes.Yellow;

            Player.GetModPlayer<AfterimagePlayer>().Request(palette);
        }

        public override void PostUpdate()
        {
            var transPlayer = Player.GetModPlayer<TransformationPlayer>();

            if (!HasOverclockAccess(transPlayer)) return;

            if (Player.HasBuff(ModContent.BuffType<OverclockBuff>()))
            {
                isOverclockBuffActive = true;

                if (Player.HasBuff(ModContent.BuffType<OverclockFocusBuff>())) 
                {
                    currentBreath -= breathDrainRate;
                }
                else 
                {
                    currentBreath -= (breathDrainRate / 3);
                }
                
                

                if (currentBreath <= 0)
                {
                    currentBreath = 0;
                    isOverclockBuffActive = false;
                    Player.ClearBuff(ModContent.BuffType<OverclockBuff>());
                    Player.ClearBuff(ModContent.BuffType<OverclockFocusBuff>());
                    isOverclockFocusActive = false;

                    if (IsChromeVariant(transPlayer))
                    {
                        CombatText.NewText(Player.getRect(), Color.Red, "STOP!");
                    }
                    else
                    {
                        CombatText.NewText(Player.getRect(), Color.Red, "BREATH!");
                    }
                }
            }
            else
            {
                if (currentBreath < maxBreath)
                {
                    currentBreath += 1f;
                }
            }
        }
    }
}