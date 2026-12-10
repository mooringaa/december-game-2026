using UnityEngine;

namespace RubysGameStudio.MonsterAtelier
{
    [CreateAssetMenu(menuName = "Ruby's Game Studio/Projectile")]
    public sealed class ProjectileDefinition : ScriptableObject
    {
        public string id, displayName;
        public Sprite portrait;
        public GameObject prefab;
    }
}
