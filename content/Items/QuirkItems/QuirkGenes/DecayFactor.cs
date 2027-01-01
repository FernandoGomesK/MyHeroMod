using MyHeroMod.content;
using MyHeroMod.content.Items.QuirkItems.QuirkSyringes;
using Terraria.ModLoader;

namespace MyHeroMod.content.Items.QuirkItems.QuirkGenes
{
    [LegacyName("DecayGene")]
    public class DecayFactor : SpecificQuirkFactor
    {
        public override QuirkType TargetQuirk => QuirkType.Decay;
    }
}
