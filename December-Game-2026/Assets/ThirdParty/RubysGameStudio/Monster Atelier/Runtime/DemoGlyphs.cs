using UnityEngine;

namespace RubysGameStudio.MonsterAtelier
{
    // Small code-native social marks; gameplay illustrations are authored bitmap sprites.
    public static class DemoGlyphs
    {
        static readonly Sprite[] icons=new Sprite[4];
        public static Sprite Social(int kind)
        {
            if(icons[kind]) return icons[kind];
            const int size=96; var texture=new Texture2D(size,size,TextureFormat.RGBA32,false);
            var pixels=new Color[size*size];
            for(int y=0;y<size;y++) for(int x=0;x<size;x++)
            {
                Vector2 p=new Vector2((x+0.5f)/size*2-1,(y+0.5f)/size*2-1); float r=p.magnitude;
                bool ink=false;
                if(kind==0) ink=Mathf.Abs(r-.82f)<.07f||(r<.84f&&(Mathf.Abs(p.y)<.055f||Mathf.Abs(Mathf.Abs(p.x)-.32f*Mathf.Sqrt(Mathf.Max(0,1-p.y*p.y)))<.055f));
                else if(kind==1) { Vector2 q=new Vector2(Mathf.Abs(p.x),Mathf.Abs(p.y)); float box=new Vector2(Mathf.Max(q.x-.52f,0),Mathf.Max(q.y-.52f,0)).magnitude; ink=Mathf.Abs(box-.23f)<.065f||Mathf.Abs(r-.35f)<.07f||(p-new Vector2(.47f,.47f)).magnitude<.1f; }
                else if(kind==2) ink=Mathf.Abs(p.x+p.y*.72f)<.11f&&Mathf.Abs(p.y)<.8f||Mathf.Abs(p.x-p.y*.72f)<.05f&&Mathf.Abs(p.y)<.8f;
                else { bool shape=Mathf.Abs(p.x)<.91f&&Mathf.Abs(p.y)<.6f; bool triangle=p.x>-.22f&&p.x<.4f&&Mathf.Abs(p.y)<(.4f-p.x)*.65f; ink=shape&&!triangle; }
                pixels[y*size+x]=ink?DemoUI.Ink:Color.clear;
            }
            texture.SetPixels(pixels); texture.Apply(); icons[kind]=Sprite.Create(texture,new Rect(0,0,size,size),new Vector2(.5f,.5f),size); return icons[kind];
        }
    }
}
