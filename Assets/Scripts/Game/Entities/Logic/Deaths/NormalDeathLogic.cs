using Game.Entities.Enemy;
using Game.Entities.Logic.Components;
using UnityEngine;

namespace Game.Entities.Logic.Deaths
{
    public class NormalDeathLogic : DeathComponent
    {
        [SerializeField] private EnemyController _controller;
        
        public override void HandleDeath()
        {
            _controller.AnimatorController.Animator.Play("Death");

            SetDrop();
            
            base.HandleDeath();
        }
    }
}