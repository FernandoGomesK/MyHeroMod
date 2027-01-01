using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;
using MyHeroMod.content.System;
using Terraria.ID;
using Terraria.Audio;
using MyHeroMod.content.Quirks.AllForOne;
using Terraria.ModLoader;
using MyHeroMod.content.Items.QuirkItems;
using MyHeroMod.content.Items.QuirkItems.QuirkEssences;


namespace MyHeroMod.content.UI.AllForOneUI
{
    public class AllForOneQuirksUI : UIState
    {
        public UIPanel MainPanel;
        public UIList quirkList;
        public UIScrollbar scrollbar;

        public override void OnInitialize()
        {
            MainPanel = new UIPanel();
            MainPanel.Width.Set(400f, 0f);
            MainPanel.Height.Set(340f, 0f);
            MainPanel.HAlign = 0.5f;
            MainPanel.VAlign = 0.5f;
            MainPanel.BackgroundColor = new Color(30, 30, 35);
            Append(MainPanel);

            UIText title = new("Stolen Quirks", 1f);
            title.HAlign = 0.5f;
            title.Top.Set(10f, 0f);
            MainPanel.Append(title);

            UIPanel listPanel = new();
            listPanel.Width.Set(340, 0);
            listPanel.Height.Set(260, 0);   
            listPanel.HAlign = 0.5f;
            listPanel.Top.Set(50, 0);
            listPanel.BackgroundColor = new Color(20, 20, 40);
            MainPanel.Append(listPanel);

            quirkList = [];
            quirkList.Width.Set(0, 1f);
            quirkList.Height.Set(0, 1f);
            listPanel.Append(quirkList);

            scrollbar = new UIScrollbar();
            scrollbar.SetView(100f, 1000f);
            scrollbar.Height.Set(0, 1f);
            scrollbar.HAlign = 1f; 
            listPanel.Append(scrollbar);
            quirkList.SetScrollbar(scrollbar);



            UIText closeButton = new("X", 1.2f)
            {
                HAlign = 0.98f
            };
            closeButton.Top.Set(10f, 0f);
            closeButton.TextColor = Color.LightGray;
            
            
            closeButton.OnMouseOver += (evt, elem) => closeButton.TextColor = Color.Red;
            closeButton.OnMouseOut += (evt, elem) => closeButton.TextColor = Color.LightGray;
            
            
            closeButton.OnLeftClick += (evt, elem) => {
                SoundEngine.PlaySound(SoundID.MenuClose);
                UISystem.HideUI();

            };
            MainPanel.Append(closeButton);
            
            
            
        }

      public void PopulateSkillList()
        {
            quirkList.Clear(); 

            Player player = Main.LocalPlayer; 
            if (player == null || !player.active) return;
            
            var afoPlayer = player.GetModPlayer<AllForOnePlayer>();

            if (afoPlayer.InternalQuirks.Count == 0)
            {
                UIText emptyText = new UIText("No Quirks Stolen Yet...", 0.9f);
                emptyText.TextColor = Color.Gray;
                emptyText.HAlign = 0.5f;
                quirkList.Add(emptyText);
                return;
            }

            foreach (QuirkType quirk in afoPlayer.InternalQuirks.ToArray())
            {
                UIPanel quirkItemPanel = new UIPanel();
                quirkItemPanel.Width.Set(0, 1f);
                quirkItemPanel.Height.Set(40, 0);
                quirkItemPanel.BackgroundColor = new Color(50, 50, 70);

                UIText quirkText = new UIText(quirk.ToString());
                quirkText.VAlign = 0.5f;
                quirkText.Left.Set(10, 0);
                quirkItemPanel.Append(quirkText);

                UIText extractButton = new UIText("[Remove]", 0.8f);
                extractButton.VAlign = 0.5f;
                extractButton.HAlign = 0.98f; 
                extractButton.TextColor = Color.Salmon;

                extractButton.OnMouseOver += (evt, elem) => extractButton.TextColor = Color.Red;
                extractButton.OnMouseOut += (evt, elem) => extractButton.TextColor = Color.Salmon;

                extractButton.OnLeftClick += (evt, elem) => {
                    SoundEngine.PlaySound(SoundID.NPCDeath11); 
                    
                    afoPlayer.InternalQuirks.Remove(quirk);

                    int essenceItemType = quirk switch
                    {
                        QuirkType.BlackWhip => ModContent.ItemType<BlackwhipEssence>(),
                        QuirkType.Blueflame => ModContent.ItemType<BlueflameEssence>(),
                        QuirkType.DangerSense => ModContent.ItemType<DangersenseEssence>(),
                        QuirkType.DarkShadow => ModContent.ItemType<DarkshadowEssence>(),
                        QuirkType.Decay => ModContent.ItemType<DecayEssence>(),
                        QuirkType.Engine => ModContent.ItemType<EngineEssence>(),
                        QuirkType.Erasure => ModContent.ItemType<ErasureEssence>(),
                        QuirkType.Explosion => ModContent.ItemType<ExplosionEssence>(),
                        QuirkType.FaJin => ModContent.ItemType<FajinEssence>(),
                        QuirkType.FierceWings => ModContent.ItemType<FierceWingsEssence>(),
                        QuirkType.Flight => ModContent.ItemType<FlightEssence>(),
                        QuirkType.Float => ModContent.ItemType<FloatEssence>(),
                        QuirkType.Rewind => ModContent.ItemType<RewindEssence>(),
                        QuirkType.OneForAll8th => ModContent.ItemType<OneForAll8thEssence>(),
                        QuirkType.OneForAll9th => ModContent.ItemType<OneForAll9thEssence>(),
                        QuirkType.OpticBlast => ModContent.ItemType<OpticBlastEssence>(),
                        QuirkType.Overclock => ModContent.ItemType<OverclockEssence>(),
                        QuirkType.Overhaul => ModContent.ItemType<OverhaulEssence>(),
                        QuirkType.Rabbit => ModContent.ItemType<RabbitEssence>(),
                        QuirkType.Rivet => ModContent.ItemType<RivetEssence>(),
                        QuirkType.SlideAndGlide => ModContent.ItemType<SlideNGlideEssence>(),
                        QuirkType.SpringLikeLimbs => ModContent.ItemType<SpringLikeEssence>(),
                        QuirkType.SuperRegeneration => ModContent.ItemType<SuperRegenEssence>(),
                        QuirkType.Tape => ModContent.ItemType<TapeEssence>(),
                        QuirkType.ZeroGravity => ModContent.ItemType<ZeroGravityEssence>(),
                        QuirkType.Gearshift => ModContent.ItemType<GearshiftEssence>(),
                        QuirkType.HalfColdHalfHot => ModContent.ItemType<HCHHEssence>(),
                        QuirkType.HellFlames => ModContent.ItemType<HellflameEssence>(),
                        _ => ItemID.None
                    };

                    if (essenceItemType != ItemID.None)
                    {
                        int itemIndex = Item.NewItem(player.GetSource_DropAsItem(), player.getRect(), essenceItemType);

                        if (Main.item[itemIndex].ModItem is BaseQuirkEssence essenceItem)
                        {
                            essenceItem.OriginPlayerName = player.name;
                        }
                    }

                    if (Main.netMode == NetmodeID.MultiplayerClient)
                    {
                    
                    }
                    
                    PopulateSkillList(); 
                };

                quirkItemPanel.Append(extractButton);
                quirkList.Add(quirkItemPanel);
            }
        }
    }}