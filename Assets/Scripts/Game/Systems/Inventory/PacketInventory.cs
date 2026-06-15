using System;
using Game.Core;
using Interfaces.Entity;
using Interfaces.Pocket;
using UnityEditor;
using UnityEngine;
using Variables.Enums.Inventory;

namespace Game.Systems.Inventory
{
    public class PacketInventory : MonoBehaviour
    {
        private ItemData _packetItem;

        public void ReplaceItem(ItemData item)
        {
            if(item.Type != ItemType.Packet)
                return;
            
            _packetItem = item;
        }

        private void RemoveItem()
        {
            _packetItem = null;
        }

        public void UseItem()
        {
            if(_packetItem == null) return;

            var item = GameBootstrap.Registry.ItemPrefabs[_packetItem.ID];
            
            Debug.Log(item.Item.Name);
            
            if (item == null) return;
            
            item.Prefab.TryGetComponent(out IPocket pocket);
            if(pocket == null) return;
            
            var isUsed = pocket.Use(gameObject);
            
            if(isUsed)
                RemoveItem();
        }
    }
}