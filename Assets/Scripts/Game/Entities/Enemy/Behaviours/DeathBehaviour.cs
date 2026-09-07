using UnityEngine;

namespace Game.Entities.Enemy.Behaviours
{
    public class DeathBehaviour : IEnemyBehaviour
    {
        private readonly EnemyController _controller;

        public DeathBehaviour(EnemyController controller)
        {
            _controller = controller;
        }
        
        public void Enter()
        {
            _controller.DeathLogic.HandleDeath();
        }

        public void Tick()
        {
            
        }

        public void Exit()
        {
            
        }
    }
}