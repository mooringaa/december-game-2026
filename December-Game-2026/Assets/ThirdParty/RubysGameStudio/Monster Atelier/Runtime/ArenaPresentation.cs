using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RubysGameStudio.MonsterAtelier
{
    public sealed class ArenaPresentation : MonoBehaviour
    {
        public static readonly string[] Names={"Woodland Clearing", "Crystal Cave", "Ancient Ruins"};
        static readonly string[] Ids={"forest", "cave", "ruins"};
        Material groundMaterial;
        Mesh groundMesh;
        Texture2D groundTexture;

        public void Show(int index,Vector2 size,float cameraHeight=12)
        {
            foreach(Transform child in transform) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
            ReleaseGround();
            string id=Ids[Mathf.Clamp(index,0,Ids.Length-1)];
            float radius=Mathf.Min(size.x,size.y)*.5f;
            float outerRadius=radius+new Vector2(cameraHeight*16f/9,cameraHeight).magnitude+6;
            var random=new System.Random();
            Ground(DemoUI.Art("arena-"+id+"-ground"),outerRadius+5,random);
            var props=Resources.LoadAll<Sprite>("MonsterAtelierDemo/Art/arena-"+id+"-variations").OrderBy(s=>s.name)
                .Concat(Resources.LoadAll<Sprite>("MonsterAtelierDemo/Art/arena-"+id+"-extra").OrderBy(s=>s.name)).ToArray();
            if(props.Length<10)throw new InvalidOperationException("Arena requires ten independent border assets: "+id);
            var back=new GameObject("Back Border Layer").transform;back.SetParent(transform,false);
            var middle=new GameObject("Middle Border Layer").transform;middle.SetParent(transform,false);
            var front=new GameObject("Foreground Border Layer").transform;front.SetParent(transform,false);
            var occupied=new List<Vector2>();
            var bag=new List<int>();
            float Between(float min,float max)=>(float)(min+random.NextDouble()*(max-min));
            int NextVariant()
            {
                if(bag.Count==0)bag.AddRange(Enumerable.Range(0,props.Length));
                int selected=random.Next(bag.Count),variant=bag[selected];bag.RemoveAt(selected);return variant;
            }
            void Place(Transform layer,Vector2 position,float width,int order)
            {
                int variant=NextVariant();
                var renderer=new GameObject("Variation "+(variant+1)).AddComponent<SpriteRenderer>();
                renderer.transform.SetParent(layer,false);renderer.transform.localPosition=position;
                renderer.sprite=props[variant];renderer.sortingOrder=order;renderer.flipX=random.Next(2)==0;
                renderer.transform.localScale=Vector3.one*(width/renderer.sprite.bounds.size.x);
                renderer.transform.localRotation=Quaternion.Euler(0,0,Between(-9,9));
            }
            // Vary both angle and radius along the circular boundary; no straight rows.
            float angle=Between(0,.2f);
            while(angle<Mathf.PI*2)
            {
                Vector2 direction=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                Vector2 position=direction*(radius+Between(2,3.7f));
                Place(middle,position,Between(2.8f,4.4f),Mathf.RoundToInt(-position.y*10)+4);
                occupied.Add(position);
                if(random.NextDouble()<.6)
                {
                    float accentAngle=angle+Between(-.07f,.07f);
                    Vector2 accent=new Vector2(Mathf.Cos(accentAngle),Mathf.Sin(accentAngle))*(radius+Between(1.5f,2.6f));
                    Place(front,accent,Between(.9f,1.65f),300);
                }
                angle+=Between(2.3f,3.5f)/(radius+2.7f);
            }
            // Scatter the deep outer belt uniformly by area, with minimum spacing.
            float innerRadius=radius+4.4f;
            int count=Mathf.CeilToInt(Mathf.PI*(outerRadius*outerRadius-innerRadius*innerRadius)/17);
            for(int placed=0,attempt=0;placed<count&&attempt<count*35;attempt++)
            {
                float a=Between(0,Mathf.PI*2);
                float r=Mathf.Sqrt(Between(innerRadius*innerRadius,outerRadius*outerRadius));
                Vector2 position=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*r;
                if(occupied.Any(other=>(other-position).sqrMagnitude<6.25f))continue;
                Place(back,position,Between(3.1f,5.2f),-500);occupied.Add(position);placed++;
            }
        }
        void Ground(Sprite source,float extent,System.Random random)
        {
            if(!source)return;
            // Preserve texture detail: one source image spans 32 world units, rather
            // than stretching a single low-resolution plate across the whole map.
            groundTexture=Instantiate(source.texture);groundTexture.name=source.name+" Repeating Ground";
            groundTexture.wrapMode=TextureWrapMode.Mirror;groundTexture.filterMode=FilterMode.Bilinear;
            groundMaterial=new Material(Shader.Find("Sprites/Default"));groundMaterial.mainTexture=groundTexture;
            float tileWidth=32,tileHeight=tileWidth*source.texture.height/source.texture.width;
            Vector2 offset=new Vector2((float)random.NextDouble()*5,(float)random.NextDouble()*5);
            Vector2 UV(float x,float y)=>new Vector2(x/tileWidth,y/tileHeight)+offset;
            groundMesh=new Mesh {name="Detailed Arena Ground"};
            groundMesh.vertices=new[]{new Vector3(-extent,-extent),new Vector3(extent,-extent),new Vector3(extent,extent),new Vector3(-extent,extent)};
            groundMesh.uv=new[]{UV(-extent,-extent),UV(extent,-extent),UV(extent,extent),UV(-extent,extent)};
            groundMesh.colors=new[]{Color.white,Color.white,Color.white,Color.white};
            groundMesh.triangles=new[]{0,2,1,0,3,2};groundMesh.RecalculateBounds();
            var floor=new GameObject("Ground",typeof(MeshFilter),typeof(MeshRenderer));floor.transform.SetParent(transform,false);
            floor.GetComponent<MeshFilter>().sharedMesh=groundMesh;
            var renderer=floor.GetComponent<MeshRenderer>();renderer.sharedMaterial=groundMaterial;renderer.sortingOrder=-2000;
        }
        void ReleaseGround()
        {
            if(groundMaterial)Destroy(groundMaterial);if(groundMesh)Destroy(groundMesh);if(groundTexture)Destroy(groundTexture);
        }
        void OnDestroy(){ReleaseGround();}
    }
}
