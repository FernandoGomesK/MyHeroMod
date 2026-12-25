using KhacesCore.Content.System.BaseProjectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MyHeroMod.content.Quirks.Rewind.Projectiles
{
    public class AreaRewindProj : BaseChannelingProj
    {
        public override string Texture => "MyHeroMod/Assets/Projectiles/PunchAttackProj";
        public float HealRadius => 200f;
        private int healTimer = 0;

        protected override int ChannelTime => 240;

        public override void SetDefaults()
        {
            Projectile.width = 400;
            Projectile.height = 400;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            base.AI();

            if (!Projectile.active)
                return;

            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }

            var rewindPlayer = owner.GetModPlayer<RewindPlayer>();

            if (rewindPlayer.RewindCharge <= 0f)
            {
                Projectile.Kill();
                return;
            }

            rewindPlayer.isAreaRewinding = true;
            Projectile.Center = owner.Center;

            Lighting.AddLight(Projectile.Center, Color.LightGoldenrodYellow.ToVector3() * 0.9f);

            healTimer++;
            if (healTimer >= 30)
            {
                healTimer = 0;

                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    Player target = Main.player[i];
                    if (!target.active || target.dead)
                        continue;

                    bool isAlly = target.whoAmI == owner.whoAmI || target.team == owner.team;
                    if (isAlly && Vector2.Distance(target.Center, Projectile.Center) <= HealRadius)
                    {
                        if (target.statLife < target.statLifeMax2)
                        {
                            target.Heal(10);
                        }
                    }
                }
            }
        }

        public override void SpawnChargingDust(Player player)
        {
            if (Main.rand.NextBool(2))
            {
                Vector2 offset = Main.rand.NextVector2CircularEdge(HealRadius, HealRadius);
                Dust d = Dust.NewDustPerfect(player.Center + offset, DustID.GoldFlame, Vector2.Zero, 100, Color.LightGoldenrodYellow, 1.2f);
                d.noGravity = true;
            }
        }

        public override void OnChargeCancelled(Player player)
        {
            // Key released early — stops healing immediately
            player.GetModPlayer<RewindPlayer>().isAreaRewinding = false;
        }

        public override void OnChargeComplete(Player player)
        {
            // Reached the full 4-second cap
            player.GetModPlayer<RewindPlayer>().isAreaRewinding = false;
        }
    }
}