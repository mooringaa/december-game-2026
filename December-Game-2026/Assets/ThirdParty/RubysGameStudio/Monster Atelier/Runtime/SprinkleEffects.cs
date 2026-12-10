using System.Collections.Generic;
using UnityEngine;

namespace RubysGameStudio.MonsterAtelier
{
    public sealed class SprinkleEffects : MonoBehaviour
    {
        sealed class Burst { public string kind; public ParticleSystem system; }
        readonly List<Burst> active=new List<Burst>();
        readonly List<Burst> pool=new List<Burst>();
        readonly Dictionary<string,Material> materials=new Dictionary<string,Material>();
        public int ActiveBursts => active.Count;
        public void Emit(string kind,Vector2 position)
        {
            var sprite=DemoUI.Art("sprinkle-"+kind);if(!sprite)return;
            int index=pool.FindIndex(b=>b.kind==kind);Burst burst;
            if(index>=0){burst=pool[index];pool.RemoveAt(index);}
            else
            {
                var go=new GameObject("Sprinkle "+kind);go.transform.SetParent(transform,false);
                var ps=go.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
                var main=ps.main;main.loop=false;main.playOnAwake=false;main.duration=1;
                main.startLifetime=new ParticleSystem.MinMaxCurve(.45f,.85f);main.startSpeed=new ParticleSystem.MinMaxCurve(.8f,2.2f);
                main.startSize=new ParticleSystem.MinMaxCurve(.16f,.3f);main.startRotation=new ParticleSystem.MinMaxCurve(0,Mathf.PI*2);
                main.simulationSpace=ParticleSystemSimulationSpace.World;main.useUnscaledTime=false;main.gravityModifier=.12f;main.maxParticles=32;
                var emission=ps.emission;emission.enabled=false;
                var shape=ps.shape;shape.enabled=true;shape.shapeType=ParticleSystemShapeType.Circle;shape.radius=.15f;
                var animation=ps.textureSheetAnimation;animation.enabled=true;animation.mode=ParticleSystemAnimationMode.Sprites;animation.AddSprite(sprite);
                var color=ps.colorOverLifetime;color.enabled=true;var gradient=new Gradient();
                gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(1,.4f),new GradientAlphaKey(0,1)});color.color=gradient;
                var size=ps.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,1,1,.2f));
                if(!materials.TryGetValue(kind,out var material)) {material=new Material(Shader.Find("Sprites/Default"));material.mainTexture=sprite.texture;materials.Add(kind,material);}
                var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=material;renderer.sortingOrder=700;
                burst=new Burst {kind=kind,system=ps};
            }
            burst.system.gameObject.SetActive(true);burst.system.transform.position=position;burst.system.Play();burst.system.Emit(kind=="despawn"?24:18);active.Add(burst);
        }
        void Update()
        {
            for(int i=active.Count-1;i>=0;i--)if(!active[i].system.IsAlive())
            {active[i].system.gameObject.SetActive(false);pool.Add(active[i]);active.RemoveAt(i);}
        }
        public void Clear()
        {
            foreach(var burst in active){burst.system.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);burst.system.gameObject.SetActive(false);pool.Add(burst);}active.Clear();
        }
        void OnDestroy(){foreach(var material in materials.Values)if(material)Destroy(material);}
    }
}
