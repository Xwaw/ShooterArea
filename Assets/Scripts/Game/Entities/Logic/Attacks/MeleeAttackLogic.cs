using Game.Entities.Enemy;
using Game.Entities.Logic.Components;
using Interfaces.Entity;
using UnityEngine;
using Variables.Enums.Entities;

namespace Game.Entities.Logic.Attacks
{
    public class MeleeAttackLogic : AttackComponent
    {
        [SerializeField] private EnemyController _controller;
        
        private void Hit()
        {
            var hitObjects = Physics2D.OverlapCircleAll(_controller.transform.position, 2f);
            foreach (var hitObject in hitObjects)
            {
                if(!hitObject.CompareTag("Player")) continue;
                
                hitObject.TryGetComponent(out IHealth victim);
                if (victim != null)
                {
                    victim.TakeDamage(_controller.Stats.Damage + Damage);
                }
            }
        }
        
        public override void Start()
        {
            _controller.AnimatorController.OnAttackHit += Hit;
            
            _controller.AnimatorController.Animator.Play("Attack");
        }

        public override void Tick()
        {
            if (!_controller.AnimatorController.IsAttacking)
            {
                _controller.StateMachine.ChangeBehaviour(EnemyBehaviour.Chase);
            }
        }

        public override void Exit()
        {
            _controller.AnimatorController.OnAttackHit -= Hit;
        }
    }
}