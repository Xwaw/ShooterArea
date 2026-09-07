using System;
using System.Collections.Generic;
using Game.Systems.Inventory;
using Game.Systems.Inventory.Pickups;
using Game.Systems.ObjectPooling;
using Game.Weapon.Base;
using Interfaces.Systems;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Entities.Logic.Components
{
    public abstract class DeathComponent : MonoBehaviour
    {
        [Serializable]
        public class DropData
        {
            public int ChanceRate;
            public ItemData Item;
        }
        public GameObject PrefabPickup;
        public List<DropData> Drops = new List<DropData>();
        private float _timer;
        
        public virtual void HandleDeath()
        {
            ObjectPoolManager.Instance.ReturnToPool(gameObject);
        }
        protected void SetDrop()
        {
            if (PrefabPickup == null || Drops.Count == 0) return;
            
            var chance = Random.Range(0, Drops.Count);
            
            var dropItem = Drops[chance];
            var chanceRate = Random.Range(0, 100);
            
            if (chanceRate <= dropItem.ChanceRate)
            {
                //Should be spawner of pickups / Objects, in future
                var instance = Instantiate(PrefabPickup, transform.position, Quaternion.identity);
                if (instance != null)
                {
                    instance.GetComponent<PickupController>().ItemData = dropItem.Item;
                }
            }
        }
    }
}