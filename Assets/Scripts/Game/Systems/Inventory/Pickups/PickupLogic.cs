using System;
using Game.Core;
using Game.Weapon.Base;
using Interfaces.Pickups;
using UnityEngine;
using Variables.Enums.Inventory;

namespace Game.Systems.Inventory.Pickups
{
    public class PickupLogic: MonoBehaviour
    {
        [SerializeField] private PickupController _controller;
        private void OnTriggerEnter2D(Collider2D collision)
        {
            switch (_controller.ItemData.Type)
            {
                case ItemType.Weapon:
                {
                    var inventory = collision.GetComponentInParent<WeaponInventory>();
                    if (inventory == null) return;

                    inventory.AddItem(_controller.ItemData);
                    break;
                }
                case ItemType.Packet:
                {
                    var inventory = collision.GetComponentInParent<PacketInventory>();
                    if (inventory == null) return;
                    inventory.ReplaceItem(_controller.ItemData);
                    break;
                }
            }

            Destroy(gameObject);
        }
    }
}