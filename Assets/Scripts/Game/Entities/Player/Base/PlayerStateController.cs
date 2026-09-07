using System;
using Game.Entities.Base;
using Game.Entities.Logic;
using Game.Entities.Player.Movement;
using Game.Systems.WeaponSpawner;
using Game.Weapon.Base;
using UnityEngine;
using Variables.Enums.Animations;

namespace Game.Entities.Player.Base
{
    public class PlayerStateController : MonoBehaviour
    {
        [SerializeField] private MovementLogic _movementLogic;
        [SerializeField] private HealthController _healthController;
        
        public CharacterState CurrentState {get; private set;}
        
        public event Action<CharacterState> OnStateChanged;

        private void Start()
        {
            RefreshState();
        }
        private void Update()
        {
            EvaluateState();
        }

        private void EvaluateState()
        {
            var newState = DetermineState();
            SetState(newState);
        }
        
        public void RefreshState()
        {
            SetState(DetermineState());
        }

        private CharacterState DetermineState()
        {
            if (_healthController.IsDead)
                return CharacterState.Death;
            
            if (_movementLogic == null)
                return CharacterState.Idle;

            if (_movementLogic.IsJumping)
                return CharacterState.Jump;

            if (_movementLogic.IsFalling)
                return CharacterState.Falling;

            if (_movementLogic.IsMoving)
                return CharacterState.Run;
            
            if(_movementLogic.IsCrouching)
                return CharacterState.Crouch;

            if (_movementLogic.IsDodging)
                return CharacterState.Dodge;

            return CharacterState.Idle;
        }

        private void SetState(CharacterState newState)
        {
            if (CurrentState == newState) return;

            CurrentState = newState;
            OnStateChanged?.Invoke(newState);
        }
    }
}
