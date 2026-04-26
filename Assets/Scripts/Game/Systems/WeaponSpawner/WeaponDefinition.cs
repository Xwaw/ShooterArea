using System;
using Game.Systems.Inventory;
using UnityEngine;

namespace Game.Systems.WeaponSpawner
{
    [Serializable]
    public class WeaponDefinition
    {
        public ItemData Item;
        public GameObject Prefab;
    }
}