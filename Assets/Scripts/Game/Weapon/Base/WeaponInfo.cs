using Enums;
using Game.Systems.AttacksPooling;
using UnityEngine;

namespace Game.Weapon.Base
{
    [CreateAssetMenu(fileName = "WeaponInfo", menuName = "Weapons/Info")]
    public class WeaponInfo : ScriptableObject
    {
        [Header("Damage")]
        public float Damage;
        public float MaxMultiplier;
    
        [Header("Fire")]
        public float FireRate;
        public float BulletsPerShot;
    
        [Header("Recoil")]
        public float RecoilPerShot;
        public float Spread;
    
        [Header("Range")]
        public int Range;
    
        [Header("Ammo")]
        public int MaxAmmo;
        public int MagazineCapacity;
        public float ReloadTime;
        public bool IsReloadingMagazine;
 
        [Header("Other")]
        public bool CanBeTwoHanded;
        public bool IsCameraAim;
        public string Name;
        public Sprite Icon;
        public WeaponCategory Category;
        public Sprite MagazineIcon;

        public AttacksFactory.ObjectType ObjectType;
        public GameObject BulletPrefab;
        public GameObject WeaponPrefab;
    }
}