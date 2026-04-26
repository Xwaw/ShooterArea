using System;
using UnityEngine;
using Variables.Enums.Weapons;

namespace Game.Weapon.Animations
{
    [RequireComponent(typeof(Animator))]
    public class WeaponAnimatorController : MonoBehaviour
    {
        private Animator _animator;

        public event Action OnMagazineIn;
        public event Action OnReloadEnd;

        private WeaponState GetCurrentState { get; set; }
        public void OnReloadEndEvent() => OnReloadEnd?.Invoke();
        public void OnMagazineInEvent() => OnMagazineIn?.Invoke();

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            
            OnReloadEnd += () => ChangeState(WeaponState.Idle);
        }

        public void ChangeState(WeaponState newState)
        {
            if (GetCurrentState == newState) return;
        
            GetCurrentState = newState;

            switch (newState)
            {
                case WeaponState.Idle:
                    _animator.Play("Idle");
                    break;
                case WeaponState.Empty:
                    _animator.Play("Empty");
                    break;
                case WeaponState.Reloading:
                    _animator.Play("Reload");
                    break;
            }
        }
    }
}
