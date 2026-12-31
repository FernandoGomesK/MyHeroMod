using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace MyHeroMod.content.System.MyHeroConfigFolder
{
    public class MyHeroServerConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ServerSide;

        [Header("WorldDestruction")]

        [DefaultValue(false)]
        public bool DecayDestroys { get; set; }

        [DefaultValue(false)]
        public bool ExplosionDestroys { get; set; }
        
        [DefaultValue(false)]
        public bool OneForAllDestroys { get; set; }
        
    }
}