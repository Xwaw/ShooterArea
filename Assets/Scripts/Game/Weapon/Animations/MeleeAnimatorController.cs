using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using Variables.Enums.Weapons;

namespace Game.Weapon.Animations
{
    public class MeleeAnimatorController : MonoBehaviour
    {
        public Animator Animator;

        public event Action OnFrameStart;
        public event Action OnFrameEnd;
        public event Action OnHitFrame;
        
        private MeleeState _currentState = MeleeState.Idle;
        
        private readonly Dictionary<MeleeState, string> _weaponStates = new Dictionary<MeleeState, string>
        {
            { MeleeState.Idle , "Idle" },
            { MeleeState.Attack1 , "Attack1"},
            { MeleeState.Attack2 , "Attack2"},
            { MeleeState.Attack3 , "Attack3"},
            { MeleeState.Attack4 , "Attack4"},
        };
        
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

        private void OnDrawGizmos()
        {
            Handles.color = Color.yellow;
            Handles.Label(transform.position - new Vector3(0, -2, 0), _currentState.ToString());
        }
    }
}