using System.Collections.Generic;
using Game.Core;
using Game.Weapon.Base;
using Game.Weapon.WeaponUses;
using JetBrains.Annotations;
using UnityEngine;

namespace Game.Systems.WeaponSpawner
{
    
    public class WeaponSpawner : MonoBehaviour
    {
        private Dictionary<int, WeaponEntry> _weapons = new();

        private void Start()
        {
            foreach (var weaponDef in GameBootstrap.Registry.ItemPrefabs)
            {
                var instance = Instantiate(weaponDef.Prefab);
                instance.SetActive(false);

                var entry = new WeaponEntry
                {
                    Prefab = weaponDef.Prefab,
                    Instance = instance,
                    WeaponLogic = instance.GetComponent<WeaponLogicBase>(),
                    IsEquipped = false
                };
                
                _weapons[weaponDef.Item.ID] = entry;
            }
        }
        public WeaponEntry GetEntryById(int weaponId)
        {
            return _weapons.GetValueOrDefault(weaponId);
        }
    }
}
