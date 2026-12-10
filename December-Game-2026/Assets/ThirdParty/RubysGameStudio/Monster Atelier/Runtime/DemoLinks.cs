using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace RubysGameStudio.MonsterAtelier
{
    public static class DemoLinks
    {
        static DemoLinkSettings settings;
        static readonly string[] Labels={"Website","Instagram","X","YouTube"};
        public static void Buttons(Transform parent,float x,float y,float width=560)
        {
            if(!settings) settings=Resources.Load<DemoLinkSettings>("MonsterAtelierDemo/SocialLinks");
            if(!settings) settings=ScriptableObject.CreateInstance<DemoLinkSettings>();
            string[] urls={settings.website,settings.instagram,settings.x,settings.youtube};
            float gap=10,w=(width-3*gap)/4;
            for(int i=0;i<4;i++)
            {
                string url=urls[i];
                var button=DemoUI.Button(parent,Labels[i],x+i*(w+gap),y,w,48,()=>Open(url));
                var label=button.GetComponentInChildren<TMPro.TextMeshProUGUI>();
                label.fontSize=17; label.rectTransform.anchoredPosition=new Vector2(45,0); label.rectTransform.sizeDelta=new Vector2(w-51,48);
                DemoUI.Portrait(button.transform,DemoGlyphs.Social(i),18,12,24);
            }
        }
        static void Open(string url)
        {
            if(!Uri.TryCreate(url,UriKind.Absolute,out var uri)||(uri.Scheme!="https"&&uri.Scheme!="http")) return;
#if UNITY_WEBGL && !UNITY_EDITOR
            RubyOpenExternal(url);
#else
            Application.OpenURL(url);
#endif
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void RubyOpenExternal(string url);
#endif
        public static void Exit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#elif !UNITY_WEBGL
            Application.Quit();
#endif
        }
    }
}
