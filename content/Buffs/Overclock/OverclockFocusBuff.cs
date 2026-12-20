using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using MyHeroMod.content.Quirks.OFA9th;
using MyHeroMod.content.Quirks.Gearshift;
using MyHeroMod.content.Quirks.Overclock;
using MyHeroMod.content.Dusts;

namespace MyHeroMod.content.Buffs.Overclock
{
    public class OverclockFocusBuff : ModBuff
    {
       
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {


            
           
            var overclockPlayer = player.GetModPlayer<OverclockPlayer>();
            var transPlayer = player.GetModPlayer<TransformationPlayer>();
            
            overclockPlayer.isOverclockFocusActive = true;

            player.moveSpeed += 3.0f;
            player.accRunSpeed += 6.0f;
            player.maxRunSpeed += 6.0f;
            player.jumpSpeedBoost += 3.0f;

            if (transPlayer.CurrentVariant == QuirkVariant.Variant1)
            {
                return;
            }
            else
            {
                //if (Main.rand.NextFloat() < 0.6f)
                //{
                //    int dustType = ModContent.DustType<ElectricityDust>();


                //    Vector2 spawnOffset = Main.rand.NextVector2CircularEdge(35f, 45f);
                //    Vector2 dustSpawnPos = player.Center + spawnOffset;


                //    Vector2 dustVelocity = new Vector2(spawnOffset.X * 0.05f, -Main.rand.NextFloat(1f, 3f));


                //    Dust.NewDustPerfect(dustSpawnPos, dustType, dustVelocity, 0, Color.Yellow, 1.2f);
                //}
            }

            //float currentChance = 0.05f;


            //switch (transPlayer.CurrentStage)
            //{
            //    case QuirkStage.Initial: currentChance = 0.05f; break;
            //    case QuirkStage.Adequation: currentChance = 0.15f; break;
            //    case QuirkStage.Intermediate: currentChance = 0.25f; break;
            //    case QuirkStage.Advanced: currentChance = 0.35f; break;
            //    case QuirkStage.Final: currentChance = 0.50f; break;
            //}

            ////if (dangerPlayer.IsOvertimeActive) currentChance *= 1.5f;
            //if (currentChance > 0.9f) currentChance = 0.9f;


            //overclockPlayer.dodgeChance = currentChance;





        }
    }
}