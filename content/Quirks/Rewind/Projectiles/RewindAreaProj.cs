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

            Lighting.AddLight(Projectile.Center, Color.LightGoldenrodYellow.ToVector3() * 1.4f);


            if (Main.netMode != NetmodeID.Server)
            {
                SpawnAreaVisuals(Projectile.Center);
            }

            healTimer++;
            if (healTimer >= 30)
            {
                healTimer = 0;


                if (Main.netMode != NetmodeID.Server)
                {
                    SpawnHealPulse(Projectile.Center);
                }

         
                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    Player target = Main.player[i];
                    if (!target.active || target.dead)
                        continue;

                    bool isAlly = target.whoAmI == owner.whoAmI || target.team == owner.team;
                    if (isAlly && Vector2.Distance(target.Center, Projectile.Center) <= HealRadius)
                    {
                        if (target.statLife < target.statLifeMax2 && target.whoAmI == Main.myPlayer)
                        {
                            target.Heal(10);
                        }
                    }
                }
            }
        }

        private void SpawnAreaVisuals(Vector2 center)
        {
            // ==== Thick Heal Boundry ====
            int ringPoints = 6;
            float baseAngle = Main.GameUpdateCount * 0.06f;
            for (int i = 0; i < ringPoints; i++)
            {
                float angle = baseAngle + MathHelper.TwoPi * i / ringPoints;
                Vector2 offset = new Vector2(HealRadius, 0f).RotatedBy(angle);
                Dust ringDust = Dust.NewDustPerfect(
                    center + offset,
                    DustID.GoldFlame,
                    offset.SafeNormalize(Vector2.Zero).RotatedBy(MathHelper.PiOver2) * 1.8f,
                    80,
                    Color.Gold,
                    1.6f
                );
                ringDust.noGravity = true;
            }

            // ==== Random Heal Aura ====
            for (int i = 0; i < 4; i++)
            {
                Vector2 edgeOffset = Main.rand.NextVector2CircularEdge(HealRadius, HealRadius);
                Dust edgeDust = Dust.NewDustPerfect(
                    center + edgeOffset,
                    DustID.YellowTorch,
                    new Vector2(0f, -Main.rand.NextFloat(1.5f, 3f)),
                    100,
                    Color.LightGoldenrodYellow,
                    1.3f
                );
                edgeDust.noGravity = true;
            }

            // ==== Iner Heal Aura ====
            for (int i = 0; i < 3; i++)
            {
                Vector2 innerOffset = Main.rand.NextVector2Circular(HealRadius * 0.85f, HealRadius * 0.85f);
                Vector2 inwardVel = (-innerOffset).SafeNormalize(Vector2.Zero) * Main.rand.NextFloat(1.5f, 3.5f);
                Dust innerDust = Dust.NewDustPerfect(
                    center + innerOffset,
                    DustID.GoldFlame,
                    inwardVel,
                    120,
                    Color.LightYellow,
                    1.2f
                );
                innerDust.noGravity = true;
            }
        }

        private void SpawnHealPulse(Vector2 center)
        {
            int burstCount = 36;
            for (int i = 0; i < burstCount; i++)
            {
                float angle = MathHelper.TwoPi * i / burstCount;
                Vector2 dir = new Vector2(1f, 0f).RotatedBy(angle);
                Dust burst = Dust.NewDustPerfect(
                    center + dir * 20f,
                    DustID.GoldFlame,
                    dir * 6.5f,
                    60,
                    Color.Gold,
                    2.0f
                );
                burst.noGravity = true;
            }
        }

        public override void SpawnChargingDust(Player player)
        {
            
        }

        public override void OnChargeCancelled(Player player)
        {
            player.GetModPlayer<RewindPlayer>().isAreaRewinding = false;
        }

        public override void OnChargeComplete(Player player)
        {
            player.GetModPlayer<RewindPlayer>().isAreaRewinding = false;
        }
    }
}