using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RubysGameStudio.MonsterAtelier
{
    public sealed class SurvivorUI : MonoBehaviour
    {
        SurvivorGame game;
        RectTransform root, content, overlay;
        readonly TextMeshProUGUI[] values=new TextMeshProUGUI[8];
        readonly TextMeshProUGUI[] buffs=new TextMeshProUGUI[3];
        readonly Slider[] shares=new Slider[4];
        readonly TextMeshProUGUI[] shareLabels=new TextMeshProUGUI[4];
        TextMeshProUGUI hpText,xpText;
        Image hpFill,xpFill;
        Action exit;
        public void Initialize(SurvivorGame game,RectTransform root,Action exit)
        {
            this.game=game; this.root=root; this.exit=exit;
            content=DemoUI.Rect(root,"Survivor Screens",0,0,1920,1080);
            overlay=DemoUI.Rect(root,"Modal",0,0,1920,1080);
            game.StateChanged+=Refresh; Refresh();
        }
        void Refresh()
        {
            DemoUI.Clear(content); DemoUI.Clear(overlay); hpText=null;
            if(!game.Running) Setup(); else if(game.GameOver) Results(); else
            {
                HUD();
                if(game.Progress.PendingLevels>0) Cards(); else if(game.Paused) Pause();
            }
        }
        void Setup()
        {
            DemoUI.Panel(content,"Background",0,0,1920,1080,DemoUI.Ink);
            DemoUI.Text(content,"MINI SURVIVOR",60,22,1300,70,52);
            DemoUI.Text(content,$"{game.Catalog.Packs.Length} installed packs / {game.Catalog.Characters.Length} characters � Build your own monster showdown",60,100,1500,38,23,DemoUI.Muted);
            DemoUI.Button(content,"Demo menu",1600,36,260,54,exit);
            for(int i=0;i<5;i++) SelectionCard(i);
            DemoUI.Button(content,"Set all enemies to slot 1",60,812,350,52,()=>{
                for(int i=1;i<4;i++) { int weight=game.EnemySelections[i].spawnPercent; game.EnemySelections[i]=game.EnemySelections[0].Copy(); game.EnemySelections[i].spawnPercent=weight; } Refresh(); });
            for(int i=0;i<3;i++)
            {
                int arena=i;
                DemoUI.Button(content,ArenaPresentation.Names[i],460+i*355,812,335,52,()=>{game.ArenaIndex=arena;Refresh();},game.ArenaIndex==i?DemoUI.Mint:DemoUI.Paper);
            }
            DemoUI.Text(content,"PICKUP DROPS",60,880,300,35,22,DemoUI.Mint);
            string[] names={"Health potion","Speed boost","Damage boost","Collect All"};
            for(int i=0;i<4;i++) { int kind=i; DemoUI.Toggle(content,names[i],game.PickupEnabled[i],60+i*280,925,v=>{game.PickupEnabled[kind]=v;Refresh();}); }
            var dropLabel=DemoUI.Text(content,$"Drop chance: {game.PickupChance:P0}",1190,883,300,32,20);
            var drop=DemoUI.Slider(content,"Chance",game.PickupChance,1190,925,v=>{game.PickupChance=v;dropLabel.text=$"Drop chance: {v:P0}";});
            drop.interactable=Array.Exists(game.PickupEnabled,v=>v);
            DemoUI.Button(content,"START RUN",1570,915,290,82,game.StartRun);
            DemoUI.Text(content,"WASD / arrows � Mouse aim � Automatic fire � Esc pause",60,975,1300,32,21,DemoUI.Muted);
            AudioSliders(content,60,1020);
        }
        void SelectionCard(int index)
        {
            float x=60+index*364;
            var panel=DemoUI.Panel(content,"Selection "+index,x,166,344,620,Color.white,"panel");
            var selection=index==0?game.PlayerSelection:game.EnemySelections[index-1];
            var heading=DemoUI.Text(panel.transform,index==0?"YOUR HERO":$"ENEMY {index} � {selection.spawnPercent}%",25,20,298,38,25,DemoUI.Mint);
            if(index>0)
            {
                int slot=index-1; shareLabels[slot]=heading;
                shares[slot]=DemoUI.Slider(panel.transform,"Spawn %",selection.spawnPercent/100f,25,62,v=>{
                    SurvivorRules.SetShare(game.EnemySelections,slot,Mathf.RoundToInt(v*100));
                    for(int j=0;j<4;j++) if(shares[j]) { shares[j].SetValueWithoutNotify(game.EnemySelections[j].spawnPercent/100f); shareLabels[j].text=$"ENEMY {j+1} � {game.EnemySelections[j].spawnPercent}%"; }
                });
            }
            var character=game.Catalog.Characters[selection.character]; var projectile=game.Catalog.Characters[selection.projectile];
            if(!selection.randomCharacter) DemoUI.Portrait(panel.transform,character.portrait,110,103,124);
            else DemoUI.Text(panel.transform,"?",110,103,124,124,90,DemoUI.Mint).alignment=TextAlignmentOptions.Center;
            DemoUI.Text(panel.transform,selection.randomCharacter?"Random from all packs":character.displayName,24,230,296,40,22);
            DemoUI.Button(panel.transform,"Choose character",24,279,296,46,()=>Picker(selection,false));
            if(index>0) DemoUI.Toggle(panel.transform,"Random character",selection.randomCharacter,26,337,v=>{selection.randomCharacter=v;Refresh();});
            if(!selection.randomCharacter) DemoUI.Portrait(panel.transform,projectile.projectilePortrait,26,386,70);
            DemoUI.Text(panel.transform,selection.randomCharacter?"Matching standard projectile":projectile.displayName+" projectile",110,380,210,72,18);
            var choose=DemoUI.Button(panel.transform,selection.randomCharacter?"Matching projectile":"Choose projectile",24,463,296,46,()=>Picker(selection,true)); choose.interactable=!selection.randomCharacter;
            if(index>0)
            {
                DemoUI.Toggle(panel.transform,"Contact damage",selection.contact,26,521,v=>selection.contact=v);
                DemoUI.Button(panel.transform,"Projectile: "+(!selection.ranged?"Off":selection.rangedMode.ToString()),24,566,296,38,()=>{
                    var mode=!selection.ranged?ProjectileAttackMode.Off:selection.rangedMode;
                    selection.rangedMode=(ProjectileAttackMode)(((int)mode+1)%3); selection.ranged=selection.rangedMode!=ProjectileAttackMode.Off; Refresh();
                }).GetComponentInChildren<TextMeshProUGUI>().fontSize=20;
            }
            else DemoUI.Button(panel.transform,game.AutoAim?"Target: Auto Aim":"Target: Mouse Aim",24,530,296,50,()=>game.SetAutoAim(!game.AutoAim)).GetComponentInChildren<TextMeshProUGUI>().fontSize=20;
        }
        void Picker(ActorSelection selection,bool projectile,int page=0)
        {
            DemoUI.Clear(overlay);
            var shade=DemoUI.Panel(overlay,"Shade",0,0,1920,1080,new Color(0,0,0,.8f)); shade.raycastTarget=true;
            var box=DemoUI.Panel(overlay,"Character Picker",170,105,1580,870,Color.white,"panel");
            DemoUI.Text(box.transform,projectile?"CHOOSE PROJECTILE":"CHOOSE CHARACTER",42,28,1250,60,34);
            DemoUI.Button(box.transform,"Close",1310,38,220,48,()=>DemoUI.Clear(overlay));
            const int perPage=15; int start=page*perPage;
            for(int i=0;i<perPage&&start+i<game.Catalog.Characters.Length;i++)
            {
                int chosen=start+i; var entry=game.Catalog.Characters[chosen];
                float x=42+(i%5)*302,y=118+(i/5)*210;
                var b=DemoUI.Button(box.transform,"",x,y,284,190,()=>{
                    if(projectile) selection.projectile=chosen;
                    else { selection.character=selection.projectile=chosen;selection.randomCharacter=false; }
                    Refresh(); });
                DemoUI.Portrait(b.transform,projectile?entry.projectilePortrait:entry.portrait,80,5,124);
                DemoUI.Text(b.transform,entry.displayName,10,134,264,46,19,DemoUI.Ink).alignment=TextAlignmentOptions.Center;
            }
            int pages=Mathf.CeilToInt(game.Catalog.Characters.Length/(float)perPage);
            DemoUI.Text(box.transform,$"Page {page+1} / {pages}",660,770,300,40,22);
            if(page>0) DemoUI.Button(box.transform,"Previous",42,764,240,52,()=>Picker(selection,projectile,page-1));
            if(page+1<pages) DemoUI.Button(box.transform,"Next",1290,764,240,52,()=>Picker(selection,projectile,page+1));
        }
        void HUD()
        {
            DemoUI.Panel(content,"HUD",0,0,1920,105,new Color(.06f,.13f,.14f,.96f));
            DemoUI.Portrait(content,game.Catalog.Characters[game.PlayerSelection.character].portrait,18,9,84);
            hpFill=Bar(content,"HP",116,15,310,new Color(.9f,.36f,.42f));
            xpFill=Bar(content,"XP",116,62,310,DemoUI.Mint);
            hpText=DemoUI.Text(content,"",151,15,260,28,19); xpText=DemoUI.Text(content,"",151,62,260,28,19);
            Icon(content,"icon-Life",120,16,27); Icon(content,"icon-Xp",120,63,27);
            string[] labels={"LEVEL","XP","TIME","SCORE","KILLS","REROLLS","HITS","PICKUPS"};
            string[] icons={"stat-level","icon-Xp","stat-time","stat-score","icon-Death","icon-Reroll","stat-hit","stat-pickups"};
            for(int i=0;i<8;i++)
            {
                float x=460+i*151; Icon(content,icons[i],x,29,42);
                DemoUI.Text(content,labels[i],x+44,15,105,28,17,DemoUI.Muted);
                values[i]=DemoUI.Text(content,"",x+44,44,105,40,26);
            }
            DemoUI.Button(content,"Pause",1700,24,180,56,()=>game.SetPaused(true));
            for(int i=0;i<3;i++) { Icon(content,"pickup-"+((PickupKind)i).ToString().ToLowerInvariant(),28+i*190,119,40); buffs[i]=DemoUI.Text(content,"",74+i*190,122,140,34,20); }
        }
        public static Image Bar(Transform parent,string label,float x,float y,float width,Color color)
        {
            var frame=DemoUI.Panel(parent,label+" Frame",x,y,width,30,DemoUI.Paper);
            DemoUI.Panel(frame.transform,"Recess",3,3,width-6,24,DemoUI.Ink);
            var viewport=DemoUI.Rect(frame.transform,label+" Fill Mask",5,5,width-10,20); viewport.gameObject.AddComponent<RectMask2D>();
            var fill=DemoUI.Panel(viewport,label+" Fill",0,0,width-10,20,color);
            fill.rectTransform.anchorMin=Vector2.zero;fill.rectTransform.anchorMax=Vector2.one;fill.rectTransform.offsetMin=fill.rectTransform.offsetMax=Vector2.zero;
            return fill;
        }
        public static void SetFill(Image fill,float ratio) { fill.rectTransform.anchorMax=new Vector2(Mathf.Clamp01(ratio),1); }
        public static void Icon(Transform parent,string name,float x,float y,float size) { DemoUI.Portrait(parent,DemoUI.Art(name),x,y,size); }
        void Update()
        {
            if(!hpText||!game.Player||game.Progress==null) return;
            hpText.text=$"{Mathf.CeilToInt(game.Player.health)} / {game.Player.maxHealth:0}";
            xpText.text=$"{game.Progress.Xp:0} / {game.Progress.RequiredXp:0}";
            string[] text={game.Progress.Level.ToString(),$"{game.Progress.Xp:0}",FormatTime(game.Elapsed),game.Score.ToString(),game.Kills.ToString(),game.Progress.Rerolls.ToString(),game.ProjectileHits.ToString(),game.PickupsCollected.ToString()};
            for(int i=0;i<8;i++) values[i].text=text[i];
            for(int i=0;i<3;i++) { bool active=game.BuffRemaining[i]>0; buffs[i].text=active?$"{game.BuffRemaining[i]:0.0}s":""; buffs[i].transform.parent.GetChild(buffs[i].transform.GetSiblingIndex()-1).gameObject.SetActive(active); }
            SetFill(hpFill,game.Player.health/game.Player.maxHealth); SetFill(xpFill,game.Progress.Xp/game.Progress.RequiredXp);
        }
        public static string FormatTime(float seconds) => $"{Mathf.FloorToInt(seconds)/60:00}:{Mathf.FloorToInt(seconds)%60:00}";
        void Cards()
        {
            var shade=DemoUI.Panel(overlay,"Card Shade",0,0,1920,1080,new Color(.02f,.07f,.06f,.9f)); shade.raycastTarget=true;
            DemoUI.Text(overlay,"LEVEL UP",90,95,1660,80,58);
            DemoUI.Text(overlay,"Choose one upgrade. The arena is paused.",90,185,1660,45,27,DemoUI.Muted);
            int count=game.Offered.Length; float gap=22,width=(1740-(count-1)*gap)/count;
            for(int i=0;i<count;i++)
            {
                var upgrade=game.Offered[i]; Color accent=upgrade.rarity==UpgradeRarity.Common?DemoUI.Mint:upgrade.rarity==UpgradeRarity.Rare?new Color(.55f,.73f,1):new Color(.88f,.58f,1);
                var card=DemoUI.Panel(overlay,upgrade.title,90+i*(width+gap),280,width,550,Color.white,"card");
                DemoUI.Text(card.transform,upgrade.rarity==UpgradeRarity.SuperRare?"SUPER RARE":upgrade.rarity.ToString().ToUpperInvariant(),30,43,width-60,40,21,DemoUI.Ink);
                DemoUI.Panel(card.transform,"Rarity",30,98,width-60,7,accent);
                DemoUI.Portrait(card.transform,upgrade.icon,(width-130)/2,125,130);
                DemoUI.Text(card.transform,upgrade.title,30,270,width-60,75,count>3?27:34,DemoUI.Ink);
                DemoUI.Text(card.transform,upgrade.description,30,350,width-60,100,22,DemoUI.Ink);
                DemoUI.Button(card.transform,"CHOOSE",30,463,width-60,58,()=>game.Choose(upgrade),accent);
            }
            DemoUI.Button(overlay,$"REROLL � {game.Progress.Rerolls} available",650,900,620,74,game.Reroll).interactable=game.Progress.Rerolls>0;
        }
        void Pause()
        {
            var shade=DemoUI.Panel(overlay,"Pause Shade",0,0,1920,1080,new Color(0,0,0,.75f)); shade.raycastTarget=true;
            var panel=DemoUI.Panel(overlay,"Pause Menu",510,180,900,720,Color.white,"panel");
            DemoUI.Text(panel.transform,"PAUSED",60,40,780,70,48);
            DemoUI.Button(panel.transform,"Resume",65,140,770,70,()=>game.SetPaused(false));
            DemoUI.Button(panel.transform,"Rerun",65,230,770,70,game.StartRun);
            DemoUI.Button(panel.transform,"Quit to demo menu",65,320,770,70,()=>{game.ExitRun();exit();});
            DemoUI.Button(panel.transform,game.AutoAim?"Target: Auto Aim":"Target: Mouse Aim",65,412,770,46,()=>game.SetAutoAim(!game.AutoAim));
            AudioSliders(panel.transform,65,490); DemoLinks.Buttons(panel.transform,65,610,770);
        }
        void Results()
        {
            DemoUI.Panel(content,"Results Shade",0,0,1920,1080,new Color(.02f,.06f,.07f,.9f));
            var panel=DemoUI.Panel(content,"Results",320,90,1280,900,Color.white,"panel");
            DemoUI.Text(panel.transform,"RUN COMPLETE",65,48,1020,80,52);
            DemoUI.Portrait(panel.transform,game.Catalog.Characters[game.PlayerSelection.character].portrait,1080,30,125);
            string[] labels={"Score","Level reached","Survival time","Enemies defeated","Projectiles fired","Projectile hits","Rerolls collected","Rerolls used","Pickups collected"};
            string[] icons={"stat-score","stat-level","stat-time","icon-Death","icon-Projectiles","stat-hit","icon-Reroll","stat-reroll-used","stat-pickups"};
            string[] numbers={game.Score.ToString(),game.Progress.Level.ToString(),FormatTime(game.Elapsed),game.Kills.ToString(),game.Shots.ToString(),game.ProjectileHits.ToString(),game.Progress.RerollsCollected.ToString(),game.Progress.RerollsUsed.ToString(),game.PickupsCollected.ToString()};
            for(int i=0;i<labels.Length;i++)
            {
                float x=65+i%4*292,y=180+i/4*135;
                Icon(panel.transform,icons[i],x,y,58); DemoUI.Text(panel.transform,labels[i],x,y+65,270,34,21,DemoUI.Muted); DemoUI.Text(panel.transform,numbers[i],x+72,y+2,195,55,35);
            }
            DemoUI.Button(panel.transform,"Full statistics",790,80,270,48,()=>RunStatisticsUI.Show(root,game.SavedRecord??game.CurrentRecord("Death")));
            DemoUI.Button(panel.transform,"RERUN",65,650,550,72,game.StartRun);
            DemoUI.Button(panel.transform,"QUIT TO DEMO MENU",655,650,560,72,()=>{game.ExitRun();exit();});
            DemoLinks.Buttons(panel.transform,300,785,680);
        }
        public static void AudioSliders(Transform parent,float x,float y)
        {
            if(!DemoAudio.Instance) return;
            DemoUI.Slider(parent,"Music",DemoAudio.Instance.MusicVolume,x,y,v=>DemoAudio.Instance.MusicVolume=v);
            DemoUI.Slider(parent,"Sound FX",DemoAudio.Instance.EffectsVolume,x+340,y,v=>DemoAudio.Instance.EffectsVolume=v);
        }
        void OnDestroy() { if(game) game.StateChanged-=Refresh; }
    }
}
