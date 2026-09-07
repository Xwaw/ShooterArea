using System;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;
using Variables.Enums.Inventory;

namespace Game.Systems.Inventory
{
    public class WeaponInventory : MonoBehaviour
    {
        public List<ItemData> Slots { get; set; } = new List<ItemData>();
        private int ActiveSlot { get; set; }
        public event Action<ItemData> OnWeaponChanged;
        private void Start()
        {
            OnWeaponChanged?.Invoke(GetActiveItem());
        }

        public void AddItem(ItemData weapon)
        {
            if (weapon.Type == ItemType.Packet)
                return;
            
            if(Slots.Count != 0)
                if(Slots[ActiveSlot].ID == 0)
                    RemoveItem(0);

            foreach (var slot in Slots)
            {
                if (slot.ID == weapon.ID)
                    return;
            }
            
            Slots.Add(weapon);
            
            if(Slots.Count == 1)
                OnWeaponChanged?.Invoke(weapon);
        }

        public void RemoveItem(int slotIndex)
        {
            Slots.RemoveAt(slotIndex);
        }

        public void DropWeapon()
        {
            if (Slots.Count == 0) return;
            
            OnWeaponChanged?.Invoke(Slots[ActiveSlot]);
            
            Slots.RemoveAt(ActiveSlot);
        }

        public void Scroll(float direction)
        {
            if (Slots.Count == 0) return;
            ActiveSlot += (int) direction;
            
            if (ActiveSlot < 0)
                ActiveSlot = Slots.Count - 1;

            if (ActiveSlot >= Slots.Count)
                ActiveSlot = 0;
            
            OnWeaponChanged?.Invoke(GetActiveItem());
        }

        public ItemData GetActiveItem()
        {
            return Slots.Count == 0 ? null : Slots[ActiveSlot];
        }
    }
}