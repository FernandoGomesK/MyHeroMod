using KhacesCore.Content.System.BaseProjectiles;
using Microsoft.Xna.Framework;
using MyHeroMod.content.Projectiles;
using MyHeroMod.content.Projectiles.DetroitSmash;
using MyHeroMod.content.Quirks.OFA8th;
using MyHeroMod.content.Quirks.OFA9th.Projectiles.AirRingExplosion;
using MyHeroMod.content.Quirks.OFA9th.Projectiles.DetroitSmash;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

namespace MyHeroMod.content.Quirks.OFA8th.Projectiles.TexasSmash
{
    public class ChargeTexasProj : BaseChannelingProj
    {
        public override string Texture => "MyHeroMod/content/Quirks/Explosion/Projectiles/HowitzerImpact/HowitzerImpactProj";

        protected override int ChannelTime => 40;
        protected override int TapThresholdTicks => 10;
        protected override float TapCooldownRefundPercent => 0.4f;

        public override void AI()
        {
            base.AI();
            Player player = Main.player[Projectile.owner];

            if (player.active && !player.dead)
            {
                player.velocity *= 0.6f;
            }

            if (Projectile.ai[0] == 1)
            {
                SoundEngine.PlaySound(new SoundStyle("MyHeroMod/Assets/Sounds/FullCowlingActivationSound"), player.position);
            }
        }

        public override void SpawnChargingDust(Player player)
        {
            if (Main.netMode == NetmodeID.Server)
                return;

            Vector2 backwardDir = -player.DirectionTo(Main.MouseWorld);

           
            if (Main.rand.NextBool(2))
            {
                Vector2 spread = backwardDir.RotatedByRandom(0.35f) * Main.rand.NextFloat(4f, 8f);
                Dust wind = Dust.NewDustDirect(player.position, player.width, player.height, DustID.Smoke, spread.X, spread.Y, 100, Color.White, 2.8f);
                wind.noGravity = true;
            }

            
            if (Main.rand.NextBool(3))
            {
                Dust spark = Dust.NewDustDirect(player.position, player.width, player.height, DustID.GoldFlame, backwardDir.X * 2f, backwardDir.Y * 2f, 80, Color.Gold, 1.8f);
                spark.noGravity = true;
            }
        }

        public override void OnTapRelease(Player player)
        {
            Vector2 direction = player.DirectionTo(Main.MouseWorld);
            TriggerTexasSmash(player, direction, damageScale: 0.75f);
        }

        public override void OnChargeCancelled(Player player)
        {
            // Cancelled early
        }

        public static void TriggerTexasSmash(Player player, Vector2 direction, float damageScale = 1f, bool singleTarget = false, NPC directTarget = null)
        {
            var ofaPlayer = player.GetModPlayer<OneForAll8thPlayer>();

            bool hurtPlayer = false;
            int maxDamage = ofaPlayer.CalculateStageDamage(50, 50, 110, 250, 700);

            float damageMultiplier = ofaPlayer.GetStockFormMulti();

            float rawFinalDamage = maxDamage * damageMultiplier * damageScale;
            int finalDamage = (int)player.GetTotalDamage(DamageClass.Melee).ApplyTo(rawFinalDamage);

            string attackName = "Texas Smash";
            if (singleTarget)
                attackName += " (Rush)";
            attackName += "!";

            //CombatText.NewText(player.getRect(), Color.Gold, attackName);


            var onomatopoeiaType = ModContent.ProjectileType<AllMightDetroitSmashOnomatopoeia>();

            int textIdx = Projectile.NewProjectile(
                    player.GetSource_FromThis(),
                    player.Center + new Vector2(0, -160f),
                    Vector2.Zero,
                    onomatopoeiaType,
                    0,
                    0f,
                    player.whoAmI
                );

            if (textIdx >= 0 && textIdx < Main.maxProjectiles)
            {
                Main.projectile[textIdx].scale = 2.5f;
            }

            float finalProjSpeed = ofaPlayer.form switch
            {
                1 => 40f,
                2 => 60f,
                _ => 30f
            };

            Vector2 velocity = direction * finalProjSpeed;
            Vector2 effectVelocity = direction * 1f;

            Vector2 baseSpawnLocation = singleTarget && directTarget != null
                ? directTarget.Center
                : player.Center + (direction * 90f);

            int projIndex = Projectile.NewProjectile(
                player.GetSource_FromThis(),
                baseSpawnLocation,
                velocity,
                ModContent.ProjectileType<PrimeTexasSmashProj>(),
                finalDamage,
                2f,
                player.whoAmI
            );

            if (singleTarget && projIndex >= 0 && projIndex < Main.maxProjectiles)
            {
                Main.projectile[projIndex].penetrate = 1;
            }

            Projectile.NewProjectile(player.GetSource_FromThis(), baseSpawnLocation, velocity, ModContent.ProjectileType<PunchAttackProj>(), 0, 0f, player.whoAmI);
            Projectile.NewProjectile(player.GetSource_FromThis(), baseSpawnLocation, effectVelocity, ModContent.ProjectileType<AirRingShotProj>(), 0, 0f, player.whoAmI);
            SoundEngine.PlaySound(new SoundStyle("MyHeroMod/Assets/Sounds/smash2") with { Volume = 0.5f }, player.position);

            if (Main.netMode != NetmodeID.Server)
            {
               
                for (int i = 0; i < 24; i++)
                {
                    Vector2 coneDir = direction.RotatedByRandom(0.45f);
                    float speed = Main.rand.NextFloat(8f, 22f);
                    Dust wind = Dust.NewDustPerfect(baseSpawnLocation, DustID.Smoke, coneDir * speed, 100, Color.White, Main.rand.NextFloat(2.0f, 3.2f));
                    wind.noGravity = true;
                }

      
                for (int i = 0; i < 20; i++)
                {
                    float angle = MathHelper.TwoPi * i / 20f;
                    Vector2 radial = direction.RotatedBy(angle) * Main.rand.NextFloat(5f, 11f);
                    Dust ring = Dust.NewDustPerfect(baseSpawnLocation, DustID.WhiteTorch, radial, 80, Color.White, 2.0f);
                    ring.noGravity = true;
                }
            }

            if (hurtPlayer)
            {
                ofaPlayer.ApplyRecoilDamage(0.15f);
            }

            float shakeIntensity = singleTarget ? 7f : 10f;
            Main.instance.CameraModifiers.Add(new PunchCameraModifier(
                player.Center, Main.rand.NextVector2CircularEdge(1f, 1f), shakeIntensity, 15f, 20, 1000f, "TexasSmashShake"));

            
            ofaPlayer.DrainEmbers(0.08f);
        }

        public override void OnChargeComplete(Player player)
        {
            var ofa8Player = player.GetModPlayer<OneForAll8thPlayer>();
            Vector2 direction = player.DirectionTo(Main.MouseWorld);
            TriggerTexasSmash(player, direction);
            ofa8Player.ApplyRecoilDamage(0.10f);
        }
    }
}