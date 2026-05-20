using Game.Entities.Logic.Chases;
using UnityEngine;
using Variables.Enums.Entities;

namespace Game.Entities.Enemy.Behaviours
{
    public class ChaseBehaviour : IEnemyBehaviour
    {
        private readonly EnemyController _controller;

        public ChaseBehaviour(EnemyController controller)
        {
            _controller = controller;
        }
        
        public void Enter()
        {
            _controller.AnimatorController.Animator.Play("Walk");
        }

        public void Tick()
        {
            var distance = Vector2.Distance(_controller.Target.position, _controller.transform.position);
            
            if(distance < _controller.ChaseLogic.AttackDistance)
            {
                _controller.StateMachine.ChangeBehaviour(EnemyBehaviour.Attack);

                return;
            }
            
            if(distance > _controller.ChaseLogic.ViewDistance)
            {
                _controller.StateMachine.ChangeBehaviour(EnemyBehaviour.Idle);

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