using Game.EffectStatus.EffectsLogics;
using Game.Entities.Enemy;
using Game.Entities.Logic.Components;
using UnityEngine;

namespace Game.Entities.Logic.Chases
{
    public class InvisibleChaseLogic : ChaseComponent
    {
        [SerializeField] private EnemyController _controller;
        public override void HandleChase()
        {
            var direction = Mathf.Sign(_controller.Target.transform.position.x - _controller.transform.position.x);
            var distance = Vector2.Distance(_controller.Target.position, _controller.transform.position);
            
            if(distance < ViewDistance)
            {
                MovementLogic.Velocity(direction);

                if (_controller.EffectController.Effects.Count == 0)
                {
                    _controller.EffectController.AddEffect(new InvisibilityEffect(1, 10));
                }
            }
        }

        public override void StopChase()
        {
            MovementLogic.Velocity(0);
        }
    }
}