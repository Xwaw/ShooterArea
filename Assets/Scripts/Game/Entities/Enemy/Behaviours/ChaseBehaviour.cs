using Game.Entities.Base;
using Game.Entities.Logic.Chases;
using Interfaces.Entity;
using UnityEngine;
using Variables.Enums.Entities;

namespace Game.Entities.Enemy.Behaviours
{
    public class ChaseBehaviour : IEnemyBehaviour
    {
        private readonly EnemyController _controller;
        private IHealth _targetHealth;

        public ChaseBehaviour(EnemyController controller)
        {
            _controller = controller;
        }
        
        public void Enter()
        {
            _controller.AnimatorController.Animator.Play("Run");
            _targetHealth = _controller.Target.TryGetComponent(out IHealth health) ? health : null;
        }

        public void Tick()
        {
            if (_controller.Target == null || _targetHealth.IsDead)
            {
                _controller.StateMachine.ChangeBehaviour(EnemyBehaviour.Idle);
                return;
            };

            var distanceX = Mathf.Abs(_controller.Target.position.x - _controller.transform.position.x);
            var distanceY = Mathf.Abs(_controller.Target.position.y - _controller.transform.position.y);
            
            if(distanceX > _controller.ChaseLogic.ViewDistance)
            {
                _controller.StateMachine.ChangeBehaviour(EnemyBehaviour.Idle);
                return;
            }
            
            if(distanceX < _controller.ChaseLogic.AttackDistance && distanceY < _controller.ChaseLogic.AttackDistance)
            {
                _controller.StateMachine.ChangeBehaviour(EnemyBehaviour.Attack);
                return;
            }
            
            _controller.ChaseLogic.HandleChase();
        }

        public void Exit()
        {
            _controller.ChaseLogic.StopChase();
        }
    }
}