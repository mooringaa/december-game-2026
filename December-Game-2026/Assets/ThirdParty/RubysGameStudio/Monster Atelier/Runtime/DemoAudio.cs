using System.Collections.Generic;
using UnityEngine;

namespace RubysGameStudio.MonsterAtelier
{
    public sealed class DemoAudio : MonoBehaviour
    {
        public static DemoAudio Instance { get; private set; }
        AudioSource music, effects;
        readonly Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
        readonly Dictionary<string,float> lastPlay=new Dictionary<string,float>();
        public float MusicVolume { get => music.volume; set { music.volume=value; PlayerPrefs.SetFloat("RubyMusic",value); } }
        public float EffectsVolume { get => effects.volume; set { effects.volume=value; PlayerPrefs.SetFloat("RubyEffects",value); } }
        void Awake()
        {
            Instance=this; music=gameObject.AddComponent<AudioSource>(); effects=gameObject.AddComponent<AudioSource>();
            music.volume=PlayerPrefs.GetFloat("RubyMusic",.5f); effects.volume=PlayerPrefs.GetFloat("RubyEffects",.5f);
            music.clip=Resources.Load<AudioClip>("MonsterAtelierDemo/Audio/music-adventure"); music.loop=true; music.Play();
        }
        public void Play(string id)
        {
            // Avoid hundreds of overlapping voices when a multishot build fills the arena.
            if(lastPlay.TryGetValue(id,out float last) && Time.unscaledTime-last<.045f) return;
            lastPlay[id]=Time.unscaledTime;
            if(!clips.TryGetValue(id,out var clip)) clips[id]=clip=Resources.Load<AudioClip>("MonsterAtelierDemo/Audio/"+id);
            if(clip) effects.PlayOneShot(clip);
        }
        void OnDestroy() { if(Instance==this) Instance=null; }
    }
}
