using System;
using UnityEngine;

namespace RubysGameStudio.MonsterAtelier
{
    [Serializable]
    public sealed class CharacterEntry
    {
        public string id, displayName, definitionPath, projectilePath;
        public Sprite portrait, projectilePortrait;
    }

    [CreateAssetMenu(menuName = "Ruby's Game Studio/Character Pack")]
    public sealed class CharacterPackManifest : ScriptableObject
    {
        public string packId, displayName;
        public CharacterEntry[] characters = Array.Empty<CharacterEntry>();
    }
}
