using System;
using Interfaces.Entity;
using Unity.VisualScripting;
using UnityEngine;

namespace Game.Entities.Base
{
    public class HealthController : MonoBehaviour, IDamageAble
    {
        [SerializeField] private int _maxHealth = 100;
        public float Health { get; private set; }
        
        public event Action OnDeath;

        public bool IsDead { get; private set; }

        private void Awake()
        {
            Health = _maxHealth;
        }

        public void TakeDamage(float damage)
        {
            if(IsDead) return;
            
            if (0 >= Health - damage)
            {
                Health = 0;

                IsDead = true;
                OnDeath?.Invoke();
                
                return;
            }
            Health -= damage;
        }
    }
}
