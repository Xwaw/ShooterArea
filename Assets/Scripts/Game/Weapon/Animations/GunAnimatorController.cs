using System;
using UnityEngine;
using Variables.Enums.Weapons;

namespace Game.Weapon.Animations
{
    [RequireComponent(typeof(Animator))]
    public class GunAnimatorController : MonoBehaviour
    {
        public Animator Animator;
        public event Action OnMagazineIn;
        private GunState GetCurrentStates { get; set; }
        public void OnMagazineInEvent() => OnMagazineIn?.Invoke();

        public void ChangeState(GunState newStates)
        {
            if (GetCurrentStates == newStates) return;
        
            GetCurrentStates = newStates;

            switch (newStates)
            {
                case GunState.Idle:
                    Animator.Play("Idle");
                    break;
                case GunState.Empty:
                    Animator.Play("Empty");
                    break;
                case GunState.Reloading:
                    Animator.Play("Reload");
                    break;
            }
        }
    }
}
