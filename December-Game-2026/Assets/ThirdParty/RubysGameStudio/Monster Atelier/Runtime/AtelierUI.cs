using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace RubysGameStudio.MonsterAtelier
{
    public sealed class AtelierUI : MonoBehaviour
    {
        readonly string[] animations={"idle","happy","cry","walk","attack","jump","hit","death"};
        readonly string[] labels={"Idle","Happy / Celebration","Cry","Walk","Attack","Jump","Hit","Death"};
        MonsterCatalog catalog; RectTransform root,body; Action exit;
        int packIndex,characterIndex; CharacterDefinition character;
        readonly List<Image> gallery=new List<Image>();
        readonly List<TextMeshProUGUI> counters=new List<TextMeshProUGUI>();
        readonly float[] clocks=new float[8];
        bool playground,paused,dead; string action; float actionTime,x,y,vy; int facing=1;
        Image actor; TextMeshProUGUI state; string forced="auto";
        public void Initialize(MonsterCatalog catalog,RectTransform parent,Action exit)
        {
            this.catalog=catalog; this.exit=exit;
            root=DemoUI.Rect(parent,"Monster Atelier UI",0,0,1920,1080);
            character=catalog.Load(catalog.Packs[0].characters[0]); Draw();
        }
        void Draw()
        {
            DemoUI.Clear(root); gallery.Clear(); counters.Clear(); actor=null;
            DemoUI.Panel(root,"Background",0,0,1920,1080,DemoUI.Ink);
            DemoUI.Text(root,"MONSTER ATELIER",55,20,1200,65,48);
            DemoUI.Text(root,"LITTLE MONSTERS  /  CHARACTER ANIMATION LAB",57,91,1200,30,18,DemoUI.Mint);
            DemoUI.Button(root,"Demo menu",1630,35,235,52,exit);
            var pack=catalog.Packs[packIndex];
            DemoUI.Button(root,"< Pack",55,146,180,52,()=>ChangePack(-1));
            DemoUI.Text(root,pack.displayName,263,146,730,52,30);
            DemoUI.Button(root,"Pack >",1020,146,180,52,()=>ChangePack(1));
            DemoUI.Button(root,playground?"Show animation gallery":"Open playground",1240,146,390,52,()=>{playground=!playground;Reset();Draw();});
            DemoUI.Button(root,paused?"Resume":"Pause",1650,146,215,52,()=>{paused=!paused;Draw();});
            for(int i=0;i<pack.characters.Length;i++)
            {
                int chosen=i; var c=pack.characters[i]; float px=55+i*182;
                var button=DemoUI.Button(root,"",px,221,172,130,()=>{characterIndex=chosen;character=catalog.Load(c);Reset();Draw();},i==characterIndex?DemoUI.Mint:DemoUI.Paper);
                DemoUI.Portrait(button.transform,c.portrait,41,0,90);
                DemoUI.Text(button.transform,c.displayName,8,89,156,35,16,DemoUI.Ink).alignment=TextAlignmentOptions.Center;
            }
            body=DemoUI.Rect(root,"Preview",55,375,1810,575);
            if(playground) DrawPlayground(); else DrawGallery();
            DemoUI.Text(root,$"{character.displayName}  ·  8 animations  ·  Native source atlases",55,968,1400,37,22,DemoUI.Muted);
            SurvivorUI.AudioSliders(root,55,1020);
            DemoLinks.Buttons(root,1240,1010,625);
            catalog.KeepOnly(new[]{character.id});
        }
        void ChangePack(int delta)
        {
            packIndex=(packIndex+delta+catalog.Packs.Length)%catalog.Packs.Length; characterIndex=0;
            character=catalog.Load(catalog.Packs[packIndex].characters[0]); Reset(); Draw();
        }
        void Reset()
        {
            Array.Clear(clocks,0,clocks.Length); action=null; actionTime=0; x=y=vy=0; facing=1; dead=false; forced="auto";
        }
        void DrawGallery()
        {
            for(int i=0;i<8;i++)
            {
                int index=i; float px=i%4*457,py=i/4*286;
                var panel=DemoUI.Panel(body,labels[i],px,py,439,272,Color.white,"panel");
                DemoUI.Text(panel.transform,labels[i],42,24,270,34,21);
                var image=DemoUI.Portrait(panel.transform,character.Animation(animations[i]).Sample(clocks[i]),105,37,205); gallery.Add(image);
                counters.Add(DemoUI.Text(panel.transform,"",42,222,295,28,14,DemoUI.Muted));
                if(i==7) DemoUI.Button(panel.transform,"Replay",305,25,110,38,()=>clocks[index]=0);
            }
        }
        void DrawPlayground()
        {
            var scene=DemoUI.Panel(body,"Woodland Playground",0,0,1810,470,Color.white); scene.sprite=DemoUI.Art("playground");
            var shadow=DemoUI.Panel(scene.transform,"Shadow",838,365,134,16,new Color(.1f,.2f,.15f,.25f),"button");
            actor=DemoUI.Portrait(scene.transform,character.Animation("idle").Sample(0),0,0,310);
            actor.rectTransform.anchorMin=actor.rectTransform.anchorMax=new Vector2(.5f,0); actor.rectTransform.pivot=new Vector2(.5f,.15f);
            actor.rectTransform.anchoredPosition=new Vector2(0,94);
            string[] actions={"jump","attack","happy","cry","hit","death","respawn"};
            string[] names={"Jump [Space]","Attack [J]","Happy [H]","Cry [C]","Hit [F]","Death [K]","Respawn [R]"};
            for(int i=0;i<actions.Length;i++)
            {
                string command=actions[i]; var b=DemoUI.Button(body,names[i],i*223,485,210,45,()=>Trigger(command));
                b.interactable=!dead||command=="respawn";
            }
            DemoUI.Button(body,"Reset",1565,485,245,45,()=>{if(!dead){Reset();Draw();}}).interactable=!dead;
            state=DemoUI.Text(body,"",0,535,1810,35,19,DemoUI.Muted);
            // Explicit forced-state selector, equivalent to the website animation selector.
            DemoUI.Button(scene.transform,"Animation: "+forced,20,18,340,45,()=>{
                if(dead)return; int index=Array.IndexOf(animations,forced)+1;
                forced=index>=animations.Length?"auto":animations[index]; action=null; actionTime=0;
                if(forced=="death") Trigger("death"); else Draw();
            }).interactable=!dead;
        }
        void Trigger(string command)
        {
            if(command=="respawn") { float previous=x; int face=facing; Reset(); x=previous; facing=face; Draw(); return; }
            if(dead)return; forced="auto";
            if(command=="death") { dead=true; y=vy=0; action="death"; actionTime=0; Draw(); return; }
            if(command=="jump") { if(y<=0)vy=7.3f; }
            else { action=command;actionTime=0; }
        }
        void Update()
        {
            if(!character||paused)return;
            float dt=Time.deltaTime;
            if(!playground)
            {
                for(int i=0;i<gallery.Count;i++)
                {
                    clocks[i]+=dt; var anim=character.Animation(animations[i]); gallery[i].sprite=anim.Sample(clocks[i]);
                    counters[i].text=$"{anim.frames.Length} frames  ·  {anim.fps:0.#} FPS  ·  {(anim.loop?"Loop":"Hold last pose")}";
                }
                return;
            }
            var keys=Keyboard.current; float direction=0;
            if(keys!=null)
            {
                if(keys.rKey.wasPressedThisFrame)Trigger("respawn");
                if(keys.spaceKey.wasPressedThisFrame||keys.wKey.wasPressedThisFrame||keys.upArrowKey.wasPressedThisFrame)Trigger("jump");
                if(keys.jKey.wasPressedThisFrame)Trigger("attack"); if(keys.hKey.wasPressedThisFrame)Trigger("happy");
                if(keys.cKey.wasPressedThisFrame)Trigger("cry"); if(keys.fKey.wasPressedThisFrame)Trigger("hit"); if(keys.kKey.wasPressedThisFrame)Trigger("death");
                direction=(keys.dKey.isPressed||keys.rightArrowKey.isPressed?1:0)-(keys.aKey.isPressed||keys.leftArrowKey.isPressed?1:0);
            }
            if(dead||action=="hit")direction=0;
            if(direction!=0) { x=Mathf.Clamp(x+direction*3.8f*75*dt,-730,730);facing=direction<0?-1:1;action=null; }
            if(forced=="jump"&&y<=0&&direction==0&&action==null)vy=7.3f;
            if(y>0||vy>0)vy-=19*dt; y=Mathf.Max(0,y+vy*dt);if(y==0)vy=0;
            actionTime+=dt;
            if(action!=null&&action!="death"&&actionTime>=character.Animation(action).Duration) { action=null;actionTime=0; }
            string current=dead?"death":action=="hit"?"hit":y>0?"jump":direction!=0?"walk":action??(forced=="auto"?"idle":forced);
            SpriteAnimation animation=character.Animation(current);
            if(current=="jump"&&y>0)
            {
                int frame=vy>3?1:vy>0?2:vy>-3?3:4; actor.sprite=animation.frames[Mathf.Min(frame,animation.frames.Length-1)];
            }
            else actor.sprite=animation.Sample(actionTime);
            actor.rectTransform.anchoredPosition=new Vector2(x,94+y*75); actor.rectTransform.localScale=new Vector3(facing,1,1);
            state.text=$"A / D or arrows: move   ·   {current.ToUpperInvariant()}   ·   {(dead?"Final pose held. Press R to respawn.":"Use the buttons or keyboard to test every animation.")}";
        }
    }
}
