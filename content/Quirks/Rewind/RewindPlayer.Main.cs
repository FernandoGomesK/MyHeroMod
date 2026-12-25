using Terraria;
using Terraria.ModLoader;
using MyHeroMod.content.Quirks.Rewind.Projectiles;

namespace MyHeroMod.content.Quirks.Rewind
{
    public class RewindPlayer : ModPlayer
    {
        public float RewindCharge = 0f;
        public int MaxRewindCharge = 100;

        public bool isSelfRewinding = false;
        public bool isAreaRewinding = false;

        public override void ResetEffects()
        {
            isAreaRewinding = false;
            isSelfRewinding = false;
        }

        public override void OnRespawn()
        {
            RewindCharge = 0f;
            isSelfRewinding = false;
            isAreaRewinding = false;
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
            else if (RewindCharge < MaxRewindCharge)
            {
                RewindCharge += 0.5f;
            }

            if (RewindCharge <= 0f)
            {
                RewindCharge = 0f;
                isAreaRewinding = false;
                isSelfRewinding = false;
            }
        }
    }
}