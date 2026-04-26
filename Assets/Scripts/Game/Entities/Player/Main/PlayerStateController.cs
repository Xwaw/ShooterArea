using System;
using Game.Entities.Player.Movement;
using UnityEngine;
using Variables.Enums.Animations;

namespace Game.Entities.Player.Main
{
    public class PlayerStateController : MonoBehaviour
    {
        [SerializeField] private MovementLogic _movementLogic;
        
        public CharacterState CurrentState {get; private set;}
        
        public event Action<CharacterState> OnStateChanged;


        private void Start()
        {
            EvaluateState();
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

        private CharacterState DetermineState()
        {
            if (_movementLogic == null)
                return CharacterState.Idle;
            
            if (_movementLogic.IsJumping)
                return CharacterState.Jump;

            if(_movementLogic.IsFalling)
                return CharacterState.Falling;

            if (_movementLogic.IsMoving)
                return CharacterState.Run;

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
