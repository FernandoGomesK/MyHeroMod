using KhacesCore.Content.System.Interfaces;
using Microsoft.Xna.Framework;
using MyHeroMod.content.Buffs.OFA8;
using MyHeroMod.content.Quirks.AllForOne;
using MyHeroMod.content.System;
using MyHeroMod.content.System.Interfaces;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;


namespace MyHeroMod.content.Quirks.OFA8th
{
    public partial class OneForAll8thPlayer : ModPlayer, IQuirkResetter, IDashModifier
    {
        public int CalculateStageDamage(int initial, int adequation, int intermediate, int advanced, int finalDmg)
        {
            var transPlayer = Player.GetModPlayer<TransformationPlayer>();
            return transPlayer.CurrentStage switch
            {
                QuirkStage.Initial => initial,
                QuirkStage.Adequation => adequation,
                QuirkStage.Intermediate => intermediate,
                QuirkStage.Advanced => advanced,
                QuirkStage.Final => finalDmg,
                _ => initial
            };
        }

        public float GetStockFormMulti()
        {
            return form switch
            {
                1 => 1.5f,
                2 => 2.5f,
                _ => 0f
            };
        }

        public void DrainEmbers(float percent)
        {
            if (!isQuirkless || embersAmount <= 0)
                return;

            int drainAmount = (int)Math.Ceiling(initialEmbers * MathHelper.Clamp(percent, 0f, 1f));
            embersAmount = Math.Max(0, embersAmount - drainAmount);

            if (embersAmount <= 0)
            {
                Player.ClearBuff(ModContent.BuffType<StockPileBuff>());
                form = 0;
            }
        }

        public void DrainEmbersOnMove(int amount)
        {
            if (!isQuirkless || embersAmount <= 0 || amount <= 0)
                return;

            embersAmount = Math.Max(0, embersAmount - amount);

            if (embersAmount <= 0)
            {
                Player.ClearBuff(ModContent.BuffType<StockPileBuff>());
                form = 0;
            }
        }

        private void CheckEmbersDepleted()
        {
            if (isQuirkless && embersAmount <= 0)
            {
                var transPlayer = Player.GetModPlayer<TransformationPlayer>();
                var afoPlayer = Player.GetModPlayer<AllForOnePlayer>();
                RemoveOneForAll8th(transPlayer, afoPlayer);
            }
        }

        public void ApplyRecoilDamage(float healthPercent)
        {
            var transPlayer = Player.GetModPlayer<TransformationPlayer>();

            if (transPlayer.Nature == NatureType.PerfectVessel)
                return;

            if (transPlayer.Nature == NatureType.ResistantBody)
            {
                healthPercent *= 0.5f;
            }

            int damageToTake = (int)(Player.statLifeMax2 * healthPercent);


            if (Player.statLife > damageToTake)
            {
                Player.statLife -= damageToTake;
                CombatText.NewText(Player.getRect(), CombatText.DamagedFriendly, damageToTake, dramatic: true);
            }
            else
            {

                Player.statLife = 0;
                var reason = PlayerDeathReason.ByCustomReason(
                    Terraria.Localization.NetworkText.FromKey("Mods.MyHeroMod.DeathMessage", Player.name)
                );
                Player.KillMe(reason, damageToTake, 0);
            }
        }
    }
}
