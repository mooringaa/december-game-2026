using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RubysGameStudio.MonsterAtelier
{
    public sealed class MonsterCatalog
    {
        public readonly CharacterPackManifest[] Packs;
        public readonly CharacterEntry[] Characters;
        readonly Dictionary<string, CharacterDefinition> loaded = new Dictionary<string, CharacterDefinition>();
        readonly Dictionary<string, ProjectileDefinition> projectiles = new Dictionary<string, ProjectileDefinition>();
        public MonsterCatalog()
        {
            Packs = Resources.LoadAll<CharacterPackManifest>("RubysGameStudio/Packs").OrderBy(p => p.packId, StringComparer.Ordinal).ToArray();
            Characters = Packs.SelectMany(p => p.characters).GroupBy(c => c.id).Select(g => g.First()).ToArray();
        }
        public CharacterDefinition Load(CharacterEntry entry)
        {
            if (!loaded.TryGetValue(entry.id, out var value))
                loaded[entry.id] = value = Resources.Load<CharacterDefinition>(entry.definitionPath);
            return value;
        }
        public ProjectileDefinition Projectile(CharacterEntry entry)
        {
            if (!projectiles.TryGetValue(entry.id, out var value))
                projectiles[entry.id] = value = Resources.Load<ProjectileDefinition>(entry.projectilePath);
            return value;
        }
        public void Release()
        {
            loaded.Clear(); projectiles.Clear();
            Resources.UnloadUnusedAssets();
        }
        public void KeepOnly(IEnumerable<string> activeIds)
        {
            var keep=new HashSet<string>(activeIds);bool removed=false;
            foreach(var id in loaded.Keys.ToArray())if(!keep.Contains(id)){loaded.Remove(id);removed=true;}
            if(removed)Resources.UnloadUnusedAssets();
        }
    }
}
