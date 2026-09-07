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

        public void Enter()
        {
            _controller.AttackLogic.Start();
        }

        public void Tick()
        {
            _controller.AttackLogic.Tick();
        }

        public void Exit()
        {
            _controller.AttackLogic.Exit();
        }
    }
}
