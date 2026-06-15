using System;
using Interfaces.Entity;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

namespace Game.Entities.Base
{
    public class HealthController : MonoBehaviour, IHealth
    {
        [SerializeField] private HurtController _hurtController;
        [SerializeField] private int _maxHealth = 100;
        public float Health { get; private set; }
        
        public event Action OnDeath;
        public event Action OnHit;
        
        private StatsController _stats;

        private bool IsDead { get; set; }

        private void Awake()
        {
            Health = _maxHealth;
            _stats = GetComponentInParent<StatsController>();
        }

        public void TakeDamage(float damage)
        {
            if(IsDead) return;
            if(_stats == null) return;
            
            var damageAmount = damage - _stats.Defence < 0 ? 0 : damage - _stats.Defence;
            
            if (0 >= Health - damageAmount)
            {
                Health = 0;

                IsDead = true;
                OnDeath?.Invoke();
                
                OnHit?.Invoke();
                
                return;
            }
            Health -= damageAmount;
            
            OnHit?.Invoke();
        }

        public void Heal(float heal)
        {
            if(IsDead) return;
            
            Health += heal;
            if (Health > _maxHealth)
                Health = _maxHealth;
        }

        private void OnDrawGizmos()
        {
            Handles.Label(transform.position, Health.ToString());
        }
    }
}
