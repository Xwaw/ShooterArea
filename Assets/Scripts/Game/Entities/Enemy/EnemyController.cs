using System;
using System.Collections.Generic;
using Game.Entities.Base;
using Game.Entities.Enemy.Behaviours;
using Game.Entities.Logic.Components;
using Game.Entities.Logic.Deaths;
using Game.Entities.Player.Movement;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using Variables.Enums.Animations;
using Variables.Enums.Entities;

namespace Game.Entities.Enemy
{
    public class EnemyController : MonoBehaviour
    {
        public HealthController HealthController;
        
        public DeathComponent DeathLogic;
        public ChaseComponent ChaseLogic;

        public EnemyAnimatorController AnimatorController;
        public EnemyStateMachine StateMachine;
        public Transform Target;
        
        public StatsController Stats;

        private readonly float _tickSpeed = 0.2f;
        private float _timeNextDecision;
        
        // Add new components: ChaseLogic, DeathLogic, AttackLogic - it means Logic will be other sequences of other enemies

        private void Awake()
        {
            Stats = GetComponentInParent<StatsController>();
            StateMachine = new EnemyStateMachine(this);
            
            StateMachine.ChangeBehaviour(EnemyBehaviour.Idle);
            HealthController.OnDeath += Death;
        }
        private void Update()
        {
            if (!AITick(_tickSpeed)) return;
            
            StateMachine.TickBehaviour();
        }

        private bool AITick(float timeDecision)
        {
            if (Time.time < _timeNextDecision) return false;
            _timeNextDecision = Time.time + timeDecision;
            return true;
        }

        private void Death()
        {
            StateMachine.ChangeBehaviour(EnemyBehaviour.Death);
        }
    }
}