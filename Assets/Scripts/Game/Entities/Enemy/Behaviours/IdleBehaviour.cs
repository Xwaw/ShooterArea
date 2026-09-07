using Interfaces.Entity;
using UnityEngine;
using Variables.Enums.Entities;

namespace Game.Entities.Enemy.Behaviours
{
    public class IdleBehaviour : IEnemyBehaviour
    {
        private readonly EnemyController _controller;

        public IdleBehaviour(EnemyController controller)
        {
            _controller = controller;
        }
        public void Enter()
        {
            _controller.AnimatorController.Animator.Play("Idle");
        }

        public void Tick()
        {
            if(_controller.Target == null) return;

            if (_controller.Target.TryGetComponent(out IHealth health) && health.IsDead)
            {
                _controller.Target = null;

                return;
            }
            
            var distance = Vector2.Distance(_controller.Target.transform.position, _controller.transform.position);

            if (distance < _controller.ChaseLogic.ViewDistance)
            {
                _controller.StateMachine.ChangeBehaviour(EnemyBehaviour.Chase);
            }
        }

        public void Exit()
        {
            
        }
    }
}