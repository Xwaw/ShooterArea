using UnityEngine;
using Variables.Enums.Inventory;

namespace Game.Systems.Inventory
{
    public class PacketInventory : MonoBehaviour
    {
        //private ItemData _packetItem;

        private void ReplaceItem(ItemData item)
        {
            if(item.Type != ItemType.Packet)
                return;
            
            //_packetItem = item.GameObject;
        }

        private void DropItem()
        {
            //if(_packetItem == null) return;
            
            //_packetItem == null;
        }

        private void UseItem()
        {
            //if(_packetItem == null) return;
            
            //_packetItem.Use();
        }
    }
}