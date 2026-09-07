using System;
using System.Collections.Generic;
using Game.Entities.Enemy.Behaviours;
using UnityEngine;
using Variables.Enums.Animations;
using Variables.Enums.Entities;

namespace Game.Entities.Enemy
{
    public class EnemyStateMachine
    { 
        private readonly EnemyController _controller;
        private readonly Dictionary<EnemyBehaviour , IEnemyBehaviour> _behaviours;
        private IEnemyBehaviour _currentState;

        public IEnemyBehaviour CurrentState => _currentState;
        public EnemyStateMachine(EnemyController controller)
        {
            _controller = controller;
            
            _behaviours = new Dictionary<EnemyBehaviour, IEnemyBehaviour>
            {
                { EnemyBehaviour.Idle, new IdleBehaviour(_controller) },
                { EnemyBehaviour.Chase,  new ChaseBehaviour(_controller) },
                { EnemyBehaviour.Attack, new AttackBehaviour(_controller) },
                { EnemyBehaviour.Death,  new DeathBehaviour(_controller) }
            };
        }

        public void ChangeBehaviour(EnemyBehaviour behaviour)
        {
            if (_currentState == _behaviours[behaviour]) return;
            
            _currentState?.Exit();
            _currentState = _behaviours[behaviour];
            _currentState.Enter();
        }

        public void TickBehaviour()
        {
            _currentState.Tick();
        }
    }
}