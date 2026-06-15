using Interfaces.Entity;
using UnityEngine;
using Variables.Enums.Entities;

namespace Game.Entities.Enemy.Behaviours
{
    public class AttackBehaviour : IEnemyBehaviour
    {
        private readonly EnemyController _controller;
        
        public AttackBehaviour(EnemyController controller)
        {
            _controller = controller;
        }

        private void Hit()
        {
            var hitObjects = Physics2D.OverlapCircleAll(_controller.transform.position, 2f);
            foreach (var hitObject in hitObjects)
            {
                if(!hitObject.CompareTag("Player")) continue;
                
                hitObject.TryGetComponent(out IHealth victim);
                if (victim != null)
                {
                    victim.TakeDamage(20f + _controller.Stats.Damage);
                }
            }
        }

        public void Enter()
        {
            _controller.AnimatorController.OnAttackHit += Hit;
            
            _controller.AnimatorController.Animator.Play("Attack");
        }

        public void Tick()
        {
            if (!_controller.AnimatorController.IsAttacking)
            {
                _controller.StateMachine.ChangeBehaviour(EnemyBehaviour.Chase);
            }
        }

        public void Exit()
        {
            _controller.AnimatorController.OnAttackHit -= Hit;
        }
    }
}
