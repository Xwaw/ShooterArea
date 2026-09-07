using System;
using System.Collections.Generic;
using Game.Systems.Inventory;
using Game.Systems.WeaponSpawner;
using UnityEngine;

namespace Game.Core
{
    [CreateAssetMenu(fileName = "Prefab Items Registry", menuName = "Registry/Items")]
    public class ItemRegistry : ScriptableObject
    {
        [Serializable]
        public class WeaponDefinition
        {
            public ItemData Item;
            public GameObject Prefab;
        }
        
        public List<WeaponDefinition> ItemPrefabs;
    }
}
