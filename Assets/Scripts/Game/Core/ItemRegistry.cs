using System.Collections.Generic;
using Game.Systems.Inventory;
using Game.Systems.WeaponSpawner;
using UnityEngine;

namespace Game.Core
{
    [CreateAssetMenu(fileName = "Prefab Items Registry", menuName = "Items/Registry")]
    public class ItemRegistry : ScriptableObject
    {
        public List<WeaponDefinition> ItemPrefabs;
    }
}
