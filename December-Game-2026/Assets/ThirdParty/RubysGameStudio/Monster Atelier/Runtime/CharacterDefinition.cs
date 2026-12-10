using System;
using UnityEngine;

namespace RubysGameStudio.MonsterAtelier
{
    [Serializable]
    public sealed class SpriteAnimation
    {
        public string id;
        public Sprite[] frames;
        public float fps;
        public bool loop;
        public float Duration => frames == null || fps <= 0 ? 0 : frames.Length / fps;
        public Sprite Sample(float elapsed) => frames == null || frames.Length == 0 ? null :
            frames[loop ? Mathf.Max(0, Mathf.FloorToInt(elapsed * fps)) % frames.Length : Mathf.Clamp(Mathf.FloorToInt(elapsed * fps), 0, frames.Length - 1)];
    }

    [CreateAssetMenu(menuName = "Ruby's Game Studio/Character")]
    public sealed class CharacterDefinition : ScriptableObject
    {
        public string id, displayName;
        public Sprite portrait;
        public GameObject prefab;
        public RuntimeAnimatorController animator;
        public float healthBarHeight=1.5f;
        public ProjectileDefinition standardProjectile;
        public SpriteAnimation[] animations;
        public SpriteAnimation Animation(string name) => Array.Find(animations, a => a.id == name);
    }
}
