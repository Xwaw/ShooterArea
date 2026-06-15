using System;
using System.Collections.Generic;
using Game.Entities.Player.Base;
using UnityEditor;
using UnityEngine;
using Variables.Enums.Animations;
using Variables.Enums.Weapons;

namespace Game.Combat.Graphics
{
    public class CombatAnimatorController : MonoBehaviour
    {
        [SerializeField] private PlayerStateController _stateController;
        public Animator Animator;

        public event Action OnFrameStart;
        public event Action OnFrameEnd;
        public event Action OnHitFrame;
        
        private MeleeState _currentState = MeleeState.Idle;
        
        private readonly Dictionary<MeleeState, string> _weaponStates = new Dictionary<MeleeState, string>
        {
            { MeleeState.Idle , "Idle" },
            { MeleeState.Attack1 , "Attack1"},
            { MeleeState.Attack2 , "Attack2"}
        };

        private void Awake()
        {
            _stateController.OnStateChanged += ChangeAnimationState;
        }
        
        public void ChangeState(MeleeState newStates)
        {
            if (_currentState == newStates) return;
        
            _currentState = newStates;

            Animator.Play(_weaponStates[newStates]);
        }

        private void OnHitAnimationFrame()
        {
            OnHitFrame?.Invoke();
        }

        private void OnAttackAnimationStart()
        {
            OnFrameStart?.Invoke();
        }
        
        private void OnAttackAnimationEnd()
        {
            OnFrameEnd?.Invoke();
        }

        private void ChangeAnimationState(CharacterState newState)
        {
            Animator.Play(newState.ToString());
        }
    }
}