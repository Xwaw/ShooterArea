using System;
using Interfaces.Entity;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

namespace Game.Entities.Base
{
    public class HealthController : MonoBehaviour, IDamageAble
    {
        [SerializeField] private HurtController _hurtController;
        [SerializeField] private int _maxHealth = 100;
        public float Health { get; private set; }
        
        public event Action OnDeath;
        public event Action OnHit;

        private bool IsDead { get; set; }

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
                
                OnHit?.Invoke();
                
                return;
            }
            Health -= damage;
            
            OnHit?.Invoke();
            
            Debug.Log(Health);
        }

        private void OnDrawGizmos()
        {
            Handles.Label(transform.position, Health.ToString());
        }
    }
}
