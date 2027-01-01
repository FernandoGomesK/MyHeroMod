using MyHeroMod.content;
using MyHeroMod.content.Items.QuirkItems.QuirkSyringes;
using Terraria.ModLoader;

namespace MyHeroMod.content.Items.QuirkItems.QuirkGenes
{
    [LegacyName("ExplosionGene")]
    public class ExplosionFactor : SpecificQuirkFactor
    {
        public override QuirkType TargetQuirk => QuirkType.Explosion;
    }
}
