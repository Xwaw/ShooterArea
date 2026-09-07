using System;

namespace Interfaces.Entity
{
    public interface IHealth
    {
        event Action OnDeath;
        void TakeDamage(float damage);
        void Heal(float heal);
        
        bool IsDead { get; }
    }
}