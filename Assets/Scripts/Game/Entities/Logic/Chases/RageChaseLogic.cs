using System;
using Game.Entities.Base;
using Game.Entities.Enemy;
using Game.Entities.Logic.Components;
using UnityEngine;

namespace Game.Entities.Logic.Chases
{
    public class RageChaseLogic : ChaseComponent
    {
        [SerializeField] private EnemyController _controller;

        private int _speedMultiplier;
        private bool _isRage;

        private void Awake()
        {
            _speedMultiplier = 1;

            _controller.HealthController.OnHit += SetRageOn;
        }

        private void OnDestroy()
        {
            _controller.HealthController.OnHit -= SetRageOn;
        }

        private void SetRageOn()
        {
            _speedMultiplier = 5;
            
            _controller.AnimatorController.Animator.Play("Walk");
            _isRage = true;
        }

        public override void HandleChase()
        {
            var direction = Mathf.Sign(_controller.Target.transform.position.x - _controller.transform.position.x);
            var distance = Vector2.Distance(_controller.Target.position, _controller.transform.position);
            
            if(distance < ViewDistance)
                MovementLogic.Velocity(direction * _speedMultiplier);
        }

        public override void StopChase()
        {
            MovementLogic.Velocity(0);
            _speedMultiplier = 1;
            _isRage = false;
            
            _controller.AnimatorController.Animator.Play("Walk");
        }
    }
}