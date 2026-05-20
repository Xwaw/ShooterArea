using System;
using Unity.VisualScripting;
using UnityEngine;
using Variables.Enums.Animations;

namespace Game.Entities.Enemy
{
    public class EnemyAnimatorController : MonoBehaviour
    {
        public Animator Animator;

        public bool IsAttacking;
        public event Action OnAttackHit;

        private void StartAttack()
        {
            IsAttacking = true;
        }
        private void HitEvent()
        {
            OnAttackHit?.Invoke();
        }

        private void EndAttack()
        {
            IsAttacking = false;
        }
    }
}