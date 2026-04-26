using System;
using Unity.VisualScripting;
using UnityEngine;
using Variables.Enums.Inventory;

namespace Game.Systems.Inventory
{
    [CreateAssetMenu(menuName = "Items/Item")]
    public class ItemData : ScriptableObject
    {
        public int ID;
        public string Name;
        public string Description;
        public Sprite Icon;
        public float Value;
        public ItemType Type;
    }
}