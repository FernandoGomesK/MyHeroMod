using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using MyHeroMod.content.Buffs.Rewind;
using System;

namespace MyHeroMod.content.Quirks.Rewind.Projectiles;

/// <summary>
/// Hand projectile that gives <see cref="RewindBuff"/> to the first allied player it touches.
/// Allies are any other player, as long as the owner is not in PvP. It never interacts with NPCs.
/// </summary>
public class SuperChargeRewindProj : ModProjectile
{
    #region Tuning

    /// <summary>Base buff duration in ticks per point of the owner's MaxRewindCharge (36 ticks = 0.6s).</summary>
    public const int TicksPerCharge = 36;

    /// <summary>Fallback duration if needed, in ticks.</summary>
    public const int MinBuffDuration = 1800; // 30 seconds

    #endregion

    public override string Texture => "MyHeroMod/Assets/Projectiles/HandProj";

    public override void SetDefaults()
    {
        Projectile.width = 32;
        Projectile.height = 32;
        Projectile.friendly = false;
        Projectile.hostile = false;
        Projectile.tileCollide = true;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 120;
        Projectile.alpha = 255;
    }

    public override Color? GetAlpha(Color lightColor) => Color.White;

    public override void AI()
    {
        Projectile.rotation = Projectile.velocity.ToRotation();

        if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2))
            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Electric);

        // Hit detection only runs on the owner's client; the buff is then synced via ApplyRewindBuff
        if (Projectile.owner != Main.myPlayer)
            return;

        Player owner = Main.player[Projectile.owner];

        for (int i = 0; i < Main.maxPlayers; i++)
        {
            Player target = Main.player[i];

            if (!IsAlly(owner, target))
                continue;

            if (Projectile.Hitbox.Intersects(target.Hitbox))
            {
                GiveBuff(owner, target);
                Projectile.Kill();
                break;
            }
        }
    }

    /// <summary>A valid target is another living player, and the owner must not be in PvP.</summary>
    private static bool IsAlly(Player owner, Player target)
    {
        return !owner.hostile
            && target.active
            && !target.dead
            && target.whoAmI != owner.whoAmI;
    }

    private void GiveBuff(Player owner, Player target)
    {
        var rewindPlayer = owner.GetModPlayer<RewindPlayer>();
        int duration = Math.Max(MinBuffDuration, rewindPlayer.MaxRewindCharge * TicksPerCharge);

        target.AddBuff(ModContent.BuffType<RewindBuff>(), duration);

        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            ModPacket packet = Mod.GetPacket();
            packet.Write((byte)MyHeroMod.MessageType.ApplyRewindBuff);
            packet.Write((byte)target.whoAmI);
            packet.Write(duration);
            packet.Send();
        }

        CombatText.NewText(target.Hitbox, Color.Cyan, "Rewinding Damage!");
        SoundEngine.PlaySound(SoundID.Item4, target.position);

        for (int i = 0; i < 10; i++)
        {
            Dust d = Dust.NewDustDirect(target.position, target.width, target.height, DustID.Torch, 0f, 0f, 0, Color.LightYellow, 1f);
            d.noGravity = true;
        }
    }
}