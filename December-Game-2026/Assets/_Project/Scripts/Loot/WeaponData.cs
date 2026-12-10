using UnityEngine;

[CreateAssetMenu(menuName = "Game/Weapon Data", fileName = "NewWeapon")]
public class WeaponData : ScriptableObject
{
    public string displayName = "Weapon";
    public Sprite icon;
    public GameObject projectilePrefab;
    public int damage = 1;
    [Tooltip("Shots per second.")]
    public float fireRate = 2f;
    public float projectileSpeed = 12f;
}
