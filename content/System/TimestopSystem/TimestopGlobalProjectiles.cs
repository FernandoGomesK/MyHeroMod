using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using MyHeroMod.content.Buffs.Gearshift;

namespace MyHeroMod.content.System
{
    public class TimeStopGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        private bool isFrozen;
        private Vector2 savedVelocity;

        public override bool PreAI(Projectile projectile)
        {
            if (TimeStopSystem.IsTimeStopped)
            {
                if (projectile.owner >= 0 && projectile.owner < Main.maxPlayers)
                {
                    Player owner = Main.player[projectile.owner];
                    var transPlayer = owner.GetModPlayer<TransformationPlayer>();

                    if (transPlayer.HasActiveQuirk(QuirkType.Overclock))
                        return base.PreAI(projectile);

                    if (transPlayer.HasActiveQuirk(QuirkType.Gearshift) && owner.HasBuff(ModContent.BuffType<TopGearBuff>()))
                        return base.PreAI(projectile);
                }

                if (!isFrozen)
                {
                    savedVelocity = projectile.velocity;
                    isFrozen = true;
                }

                projectile.velocity = Vector2.Zero;
                projectile.frameCounter = 0;

                if (projectile.timeLeft > 0)
                    projectile.timeLeft++;

                return false;
            }

            if (isFrozen)
            {
                projectile.velocity = savedVelocity;
                isFrozen = false;
            }

            return base.PreAI(projectile);
        }
    }
}