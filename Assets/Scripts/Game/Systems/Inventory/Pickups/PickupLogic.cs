using System;
using Game.Core;
using Game.Weapon.Base;
using Interfaces.Pickups;
using UnityEngine;

namespace Game.Systems.Inventory.Pickups
{
    public class PickupLogic: MonoBehaviour
    {
        [SerializeField] private PickupController _controller;
        private void OnTriggerEnter2D(Collider2D collision)
        {
            var inventory = collision.GetComponentInParent<WeaponInventory>();
            if (inventory == null) return;

            inventory.AddItem(_controller.ItemData);

            Destroy(gameObject);
        }
    }
}