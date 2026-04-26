using System;
using Game.Core;
using Game.Weapon.Base;
using Interfaces.Pickups;
using UnityEngine;

namespace Game.Systems.Inventory.Pickups
{
    public class ItemPickup: MonoBehaviour
    {
        [SerializeField] private ItemData _itemData;
        private void OnTriggerEnter2D(Collider2D collision)
        {
            var inventory = collision.GetComponentInParent<WeaponInventory>();
            if (inventory == null) return;

            inventory.AddItem(_itemData);

            Destroy(gameObject);
        }
    }
}