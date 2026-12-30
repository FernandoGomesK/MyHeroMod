using MyHeroMod.content.Buffs.Rewind;
using MyHeroMod.content.Quirks.Rewind.Projectiles;
using Terraria;
using Terraria.ModLoader;

namespace MyHeroMod.content.Quirks.Rewind
{
    public class RewindPlayer : ModPlayer
    {
        public float RewindCharge = 0f;
        public int MaxRewindCharge = 100;

        public bool isSelfRewinding = false;
        public bool isAreaRewinding = false;

        public bool isOnCooldown = false;

        public override void ResetEffects()
        {
            isAreaRewinding = false;
            isSelfRewinding = false;
            isOnCooldown = false;
        }

        public override void OnRespawn()
        {
            RewindCharge = 0f;
            isSelfRewinding = false;
            isAreaRewinding = false;
            isOnCooldown = false;
        }

        public override void PreUpdate()
        {
            var transPlayer = Player.GetModPlayer<TransformationPlayer>();
            MaxRewindCharge = transPlayer.CurrentStage switch
            {
                QuirkStage.Initial => 100,
                QuirkStage.Adequation => 150,
                QuirkStage.Intermediate => 150,
                QuirkStage.Advanced => 200,
                QuirkStage.Final => 300,
                _ => 100
            };

            if (RewindCharge > MaxRewindCharge)
                RewindCharge = MaxRewindCharge;
        }

        public override void PostUpdate()
        {
            bool hasAreaProj = Player.ownedProjectileCounts[ModContent.ProjectileType<AreaRewindProj>()] > 0;
            bool hasSelfProj = Player.ownedProjectileCounts[ModContent.ProjectileType<SelfRewindProj>()] > 0;
            bool onCooldown = Player.HasBuff(ModContent.BuffType<RewindCooldownBuff>());

            isOnCooldown = onCooldown;

            if (hasAreaProj)
            {
                isAreaRewinding = true;
                RewindCharge -= 2f;
            }
            else if (hasSelfProj)
            {
                isSelfRewinding = true;
                RewindCharge -= 1f;
            }
            else if (!onCooldown && RewindCharge < MaxRewindCharge)
            {
                var transPlayer = Player.GetModPlayer<TransformationPlayer>();
                float rechargeRate = transPlayer.CurrentStage switch
                {
                    QuirkStage.Initial => 0.2f,
                    QuirkStage.Adequation => 0.2f,
                    QuirkStage.Intermediate => 0.5f,
                    QuirkStage.Advanced => 0.5f,
                    QuirkStage.Final => 0.8f,
                    _ => 0.2f
                };

                RewindCharge += rechargeRate;
            }

            if (RewindCharge <= 0f)
            {
                if (hasAreaProj || hasSelfProj)
                {
                    Player.AddBuff(ModContent.BuffType<RewindCooldownBuff>(), 1200);
                    isOnCooldown = true;
                }

                RewindCharge = 0f;
                isAreaRewinding = false;
                isSelfRewinding = false;
            }
        }
    }
}