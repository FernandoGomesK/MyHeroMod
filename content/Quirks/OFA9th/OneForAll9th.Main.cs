using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Microsoft.Xna.Framework.Graphics;
using Terraria.ModLoader;
using Terraria.ID;
using MyHeroMod.content;

using MyHeroMod.content.Buffs;
using MyHeroMod.content.Debuffs;
using MyHeroMod.content.Quirks.OFA9th.Projectiles;
using Terraria.Audio;
using System.Collections.Generic;
using MyHeroMod.content.System;
using KhacesCore.Content.System.Interfaces;
using KhacesCore.Content.System;
using MyHeroMod.content.Quirks.BlackWhip.Projectiles.BlackWhip;
using MyHeroMod.content.Quirks.BlackWhip.Projectiles.BlackChain;
using MyHeroMod.content.Quirks.BlackWhip.Projectiles.BlackWhipStun;
using MyHeroMod.content.Quirks.BlackWhip.Projectiles.PinpointFocus;
using MyHeroMod.content.System.Interfaces;
using System;
using MyHeroMod.content.Quirks.AllForOne;
using Humanizer;
using MyHeroMod.content.Buffs.Gearshift;
using MyHeroMod.content.Buffs.Dangersense;
using MyHeroMod.content.Buffs.Fajin;
using MyHeroMod.content.Buffs.Float;
using MyHeroMod.content.Buffs.OFA9;
using MyHeroMod.content.Buffs.Blackwhip;
using MyHeroMod.content.Buffs.Smokescreen;
using MyHeroMod.content.Buffs.Rewind;




namespace MyHeroMod.content.Quirks.OFA9th
{
    // ========================================= Main ===============================================================================
    public partial class OneForAll9thPlayer : ModPlayer, IQuirkResetter, IDashModifier, IStrainSource
    {
        public CorePlayer Core => Player.GetModPlayer<CorePlayer>();
        bool IStrainSource.IsStrainActive => Player.GetModPlayer<TransformationPlayer>().HasActiveQuirk(QuirkType.OneForAll9th);
        
        // ========================================= isQuirkless =======================================================================

        public bool isQuirkless = false;

        public int timeUsed = 0;
        public readonly int maxTimeUsed = 7200;

        public readonly int baseEmbersAmount = 1200;
        public int embersAmount = 0;
        public int initialEmbers = 0;

        public int EmberBar => Math.Max(embersAmount, 0);

        public void SetEmbers()
        {
            embersAmount = timeUsed + baseEmbersAmount;
            initialEmbers = timeUsed + baseEmbersAmount;
        }

        public int StrainPenaltyPerSecond { get; set; }
        public bool IsLethalStrain => true;

        public void AddStrain(int amount)
        {
            if (Player.HasBuff(ModContent.BuffType<RewindDrugBuff>()) || Player.HasBuff(ModContent.BuffType<RewindBuff>()))
                return;

            var transPlayer = Player.GetModPlayer<TransformationPlayer>(); 
            var AFOPlayer = Player.GetModPlayer<AllForOnePlayer>();

            if (isQuirkless)
            {
                embersAmount -= amount;

                if (embersAmount <= 0)
                {
                    RemoveOneForAll9th(transPlayer, AFOPlayer);
                }

                return;
            }

            Core.currentStrain += amount;
            if (timeUsed < maxTimeUsed) { timeUsed += 1; }

            if (Core.currentStrain <= 0) { Core.currentStrain = 0; }
            else if (Core.currentStrain >= Core.maxStrain)
            {
                Core.currentStrain = Core.maxStrain;
                Player.ClearBuff(ModContent.BuffType<FullCowlingBuff>());
            }
        }

        private void RemoveOneForAll9th(TransformationPlayer transPlayer, AllForOnePlayer AFOPlayer)
        {
            if (transPlayer.ActiveQuirks.Contains(QuirkType.OneForAll9th))
                transPlayer.ActiveQuirks.Remove(QuirkType.OneForAll9th);

            if (AFOPlayer.HasInternalQuirk(QuirkType.OneForAll9th))
                AFOPlayer.InternalQuirks.Remove(QuirkType.OneForAll9th);

            Player.ClearBuff(ModContent.BuffType<FullCowlingBuff>());
            FullReset();

            embersAmount = 0;
            timeUsed = 0;
            isQuirkless = false;
        }

        // ======================= Support Items ===========================================================

        
        public bool isAirForceOn = false;

        public bool isIronSolesOn = false;
        public bool isMidGauntletsOn = false;

        // Full Cowling
        public bool isFullCowlingBuffActive = false;


        // ================================== Fingers =====================================================

        public int currentFingers = 10;
        public int MaxFingers = 10;
        public int fingerRegen = 0;
        public int fingerTimer = 800;

        // ============================================ Parallel Processing ======================================================
        public int ParallelProcessing = 0;
        public int MaxParallelProcessing = 0;

        // Activations
    
        private int ElectricSoundTimer = 0;

        
        public int percentage = 0;

        public bool hasTakenDashDamage = false;
        
        // ========================================== reset ========================================================================
        
        public void FullReset()
        {
            currentFingers = 10;
            ParallelProcessing = 0;
            ElectricSoundTimer = 0;
            percentage = 0;
            isFullCowlingBuffActive = false;
            Player.ClearBuff(ModContent.BuffType<FullCowlingBuff>());
            StrainPenaltyPerSecond = 0;
            isQuirkless = false;
            timeUsed = 0;

        }

        public override void OnRespawn()
        {
            currentFingers = 10;
            ElectricSoundTimer = 0;
            percentage = 0;
            isFullCowlingBuffActive = false;
            StrainPenaltyPerSecond = 0;
        }
        
        // ==================================================================================================================
        public override void PreUpdate()
        {

            if (!Player.GetModPlayer<TransformationPlayer>().HasActiveQuirk(QuirkType.OneForAll9th))
            {
                return; 
            } 

         
            if (currentFingers < MaxFingers)
            {
                fingerRegen++;
                if (fingerRegen >= fingerTimer)
                {
                    currentFingers++;
                    Main.NewText("Finger Regenerated", Color.White);
                    fingerRegen = 0; 
                }
            }
            else
            {
                fingerRegen = 0;
            }
        }
                
        public List<QuirkType> InternalQuirks = new List<QuirkType>();
        

        public bool HasInternalQuirk(QuirkType type)
        {
            return InternalQuirks.Contains(type);
        }
                

        public override void ResetEffects()
        {
            
            isFullCowlingBuffActive = false;
            ParallelProcessing = 0;
            isMidGauntletsOn = false;
            isAirForceOn = false;  
            isIronSolesOn = false;


            var dashPlayer = Player.GetModPlayer<DashPlayer>();
            
            if (!dashPlayer.IsDashing) 
            {
                hasTakenDashDamage = false;
            }

            
            if (!Player.GetModPlayer<TransformationPlayer>().HasActiveQuirk(QuirkType.OneForAll9th))
            {
                return; 
            }
            
            var transPlayer = Player.GetModPlayer<TransformationPlayer>();
            var ofaPlayer = Player.GetModPlayer<OneForAll9thPlayer>();

            UnlockQuirks();

            if (transPlayer.HasActiveQuirk(QuirkType.OneForAll9th))
            {
                if (Player.HasBuff(ModContent.BuffType<FloatBuff>())) { ParallelProcessing++; }
                if (Player.HasBuff(ModContent.BuffType<GearshiftBuff>())) { ParallelProcessing++; }
                if (Player.HasBuff(ModContent.BuffType<DangerSenseBuff>())) { ParallelProcessing++; }
                if (Player.HasBuff(ModContent.BuffType<SmokescreenBuff>())) { ParallelProcessing++; }
                if (Player.HasBuff(ModContent.BuffType<FaJinActiveBuff>())) { ParallelProcessing++; }
                if (Player.HasBuff(ModContent.BuffType<FullCowlingBuff>())) { ParallelProcessing++; }
                if (Player.HasBuff(ModContent.BuffType<OverlayBuff>())) {ParallelProcessing++;} 
                if (Player.HasBuff(ModContent.BuffType<OverlayBuff>()) && Player.HasBuff(ModContent.BuffType<GearshiftRecoil>())) {ParallelProcessing++;} 
                         
            }
            
            if (transPlayer.HasActiveQuirk(QuirkType.OneForAll9th))
            {
                if (transPlayer.CurrentStage == QuirkStage.Initial) MaxParallelProcessing = 0; 
                else if (transPlayer.CurrentStage == QuirkStage.Adequation) MaxParallelProcessing = 1; 
                else if (transPlayer.CurrentStage == QuirkStage.Intermediate) MaxParallelProcessing = 2; 
                else if (transPlayer.CurrentStage == QuirkStage.Advanced) MaxParallelProcessing = 4; 
                else if (transPlayer.CurrentStage >= QuirkStage.Final) MaxParallelProcessing = 6; 
            }
            else
            {
                MaxParallelProcessing = 0;
            }
        }

        public override void PostUpdateMiscEffects()
        {
            
            if (!Player.GetModPlayer<TransformationPlayer>().HasActiveQuirk(QuirkType.OneForAll9th))
            {
                StrainPenaltyPerSecond = 0;
                return; 
            }
            var transPlayer = Player.GetModPlayer<TransformationPlayer>();

            if (Player.ownedProjectileCounts[ModContent.ProjectileType<BlackWhipProjectile>()] >= 1) { ParallelProcessing++; }
            if (Player.ownedProjectileCounts[ModContent.ProjectileType<BlackChainProjectile>()] >= 1) { ParallelProcessing++; }
            if (Player.ownedProjectileCounts[ModContent.ProjectileType<BlackWhipStunProj>()] >= 1) { ParallelProcessing++; }
            if (Player.ownedProjectileCounts[ModContent.ProjectileType<PinpointFocusProj>()] >= 1) { ParallelProcessing++; }

            if (currentFingers < MaxFingers)
            {
        
                Player.AddBuff(ModContent.BuffType<FingersBuff>(), 2); 
            }

        
           int strainDrain = (transPlayer.CurrentStage, percentage) switch
            {
                (QuirkStage.Adequation, 5)  => 8,
                (QuirkStage.Adequation, 10) => 15,
                (QuirkStage.Adequation, 20) => 20,
                (QuirkStage.Adequation, 45) => 50,
                (QuirkStage.Adequation, 100) => 100,

                (QuirkStage.Intermediate, 5)  => 4,
                (QuirkStage.Intermediate, 10) => 10,
                (QuirkStage.Intermediate, 20) => 15,
                (QuirkStage.Intermediate, 45) => 40,
                (QuirkStage.Intermediate, 100) => 100,

                (QuirkStage.Advanced, 5)  => 2,
                (QuirkStage.Advanced, 10) => 5,
                (QuirkStage.Advanced, 20) => 8,   
                (QuirkStage.Advanced, 45) => 30,
                (QuirkStage.Advanced, 100) => 60,

                (QuirkStage.Final, 5)  => 0,
                (QuirkStage.Final, 10) => 3,      
                (QuirkStage.Final, 20) => 4,
                (QuirkStage.Final, 45) => 15,
                (QuirkStage.Final, 100) => 30,

                _ => 0
            };

            if (ParallelProcessing > 0)
            {
                Player.AddBuff( ModContent.BuffType<ParallelProcessingBuff>(), 2);
                if (ParallelProcessing > 1)
                {
                    int multiQuirkTax = (ParallelProcessing - 1) * 3;
                    strainDrain += multiQuirkTax;
                }
            }

            if (isMidGauntletsOn)
            {
                strainDrain = (int)(strainDrain * 0.65f);
            }

            if (isFullCowlingBuffActive)
            {
                HandleFullCowlingEffects();
                Lighting.AddLight(Player.Center, Color.LimeGreen.ToVector3() * 1.0f);
                ElectricSoundTimer++;
                StrainPenaltyPerSecond = Player.HasBuff(ModContent.BuffType<RewindDrugBuff>()) || Player.HasBuff(ModContent.BuffType<RewindBuff>()) ? 0 : strainDrain;
            }
            else
            {
                StrainPenaltyPerSecond = 0;
            }

        }
        
    }
}