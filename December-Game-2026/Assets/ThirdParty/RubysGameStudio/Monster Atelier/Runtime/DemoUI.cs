using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace RubysGameStudio.MonsterAtelier
{
    public static class DemoUI
    {
        public static readonly Color Ink = new Color32(23, 42, 44, 255);
        public static readonly Color Paper = new Color32(249, 239, 215, 255);
        public static readonly Color Mint = new Color32(152, 215, 180, 255);
        public static readonly Color Muted = new Color32(163, 183, 177, 255);
        static TMP_FontAsset font;
        public static TMP_FontAsset Font => font ? font : font = Resources.Load<TMP_FontAsset>("MonsterAtelierDemo/Font");
        static Sprite[] uiSprites,icons,stats,collection,particles;
        public static void ResetArtCache() { uiSprites=icons=stats=collection=particles=null; }
        public static Sprite Art(string name)
        {
            var sprite=Resources.Load<Sprite>("MonsterAtelierDemo/Art/"+name);
            if(sprite)return sprite;
            if(uiSprites==null)uiSprites=Resources.LoadAll<Sprite>("MonsterAtelierDemo/Art/ui-kit");
            sprite=Array.Find(uiSprites,s=>s.name==name);if(sprite)return sprite;
            if(icons==null)icons=Resources.LoadAll<Sprite>("MonsterAtelierDemo/Art/icons");
            sprite=Array.Find(icons,s=>s.name==name); if(sprite)return sprite;
            if(stats==null)stats=Resources.LoadAll<Sprite>("MonsterAtelierDemo/Art/stats-icons");
            sprite=Array.Find(stats,s=>s.name==name);if(sprite)return sprite;
            if(collection==null)collection=Resources.LoadAll<Sprite>("MonsterAtelierDemo/Art/collection-icons");
            sprite=Array.Find(collection,s=>s.name==name);if(sprite)return sprite;
            if(particles==null)particles=Resources.LoadAll<Sprite>("MonsterAtelierDemo/Art/sprinkle-particles");
            return Array.Find(particles,s=>s.name==name);
        }
        public static RectTransform Canvas(string name)
        {
            var canvas = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080); scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var root = new GameObject("16x9 Design Surface", typeof(RectTransform)).GetComponent<RectTransform>();
            root.SetParent(canvas.transform, false); root.anchorMin = root.anchorMax = new Vector2(.5f,.5f); root.sizeDelta = new Vector2(1920,1080);
            if (!UnityEngine.Object.FindAnyObjectByType<EventSystem>())
                new GameObject("Input System UI", typeof(EventSystem), typeof(InputSystemUIInputModule));
            return root;
        }
        public static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
        {
            var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(parent,false);
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0,1); r.anchoredPosition = new Vector2(x,-y); r.sizeDelta = new Vector2(w,h); return r;
        }
        public static Image Panel(Transform parent, string name, float x,float y,float w,float h,Color color, string art = null)
        {
            var image = Rect(parent,name,x,y,w,h).gameObject.AddComponent<Image>(); image.color=color;
            if (art != null) { image.sprite=Art(art); if(image.sprite) image.type=Image.Type.Sliced; }
            image.raycastTarget=false; return image;
        }
        public static TextMeshProUGUI Text(Transform parent,string text,float x,float y,float w,float h,float size=24,Color? color=null)
        {
            var label=Rect(parent,text,x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();
            label.font=Font; label.text=text; label.fontSize=size; label.color=color??Paper;
            label.alignment=TextAlignmentOptions.MidlineLeft; label.enableWordWrapping=true; label.raycastTarget=false;
            return label;
        }
        public static Button Button(Transform parent,string text,float x,float y,float w,float h,Action click,Color? tint=null)
        {
            var image=Panel(parent,text,x,y,w,h,tint??Mint,"button"); image.raycastTarget=true;
            var button=image.gameObject.AddComponent<Button>(); button.targetGraphic=image;
            var colors=button.colors; colors.highlightedColor=new Color(1.12f,1.12f,1.12f); colors.pressedColor=new Color(.75f,.85f,.8f); colors.disabledColor=new Color(.4f,.45f,.42f); button.colors=colors;
            var label=Text(image.transform,text,12,0,w-24,h,24,Ink); label.alignment=TextAlignmentOptions.Center;label.fontStyle=FontStyles.Bold;
            button.onClick.AddListener(()=>{ DemoAudio.Instance?.Play("ui"); click(); }); return button;
        }
        public static Image Portrait(Transform parent,Sprite sprite,float x,float y,float size)
        {
            var image=Panel(parent,"Portrait",x,y,size,size,Color.white); image.sprite=sprite; image.preserveAspect=true; return image;
        }
        public static Toggle Toggle(Transform parent,string text,bool value,float x,float y,Action<bool> changed)
        {
            var box=Rect(parent,text,x,y,270,35); var toggle=box.gameObject.AddComponent<Toggle>();
            var bg=Panel(box,"Checkbox",0,4,28,28,Paper); bg.raycastTarget=true;
            var tick=Panel(bg.transform,"Enabled",6,6,16,16,Ink); toggle.targetGraphic=bg; toggle.graphic=tick;
            Text(box,text,40,0,230,35,19); toggle.isOn=value; toggle.onValueChanged.AddListener(v=>changed(v)); return toggle;
        }
        public static Slider Slider(Transform parent,string label,float value,float x,float y,Action<float> changed)
        {
            Text(parent,label,x,y,130,30,18,Muted); var root=Rect(parent,label+" Slider",x+135,y,155,30);
            var bg=Panel(root,"Track",0,12,155,7,Muted); bg.raycastTarget=true;
            var area=Rect(root,"Handle Area",7,0,141,30);
            var handle=Panel(area,"Handle",0,4,14,24,Mint); handle.raycastTarget=true;
            handle.rectTransform.pivot=new Vector2(.5f,.5f);
            var slider=root.gameObject.AddComponent<Slider>(); slider.targetGraphic=handle; slider.handleRect=handle.rectTransform;
            slider.minValue=0; slider.maxValue=1; slider.value=value; slider.onValueChanged.AddListener(v=>changed(v)); return slider;
        }
        public static void Clear(Transform parent)
        {
            for(int i=parent.childCount-1;i>=0;i--) { var child=parent.GetChild(i).gameObject; child.SetActive(false); UnityEngine.Object.Destroy(child); }
        }
    }
}
