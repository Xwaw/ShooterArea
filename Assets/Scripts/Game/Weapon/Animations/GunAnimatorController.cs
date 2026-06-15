using System;
using Game.Weapon.Base;
using UnityEditor;
using UnityEngine;
using Variables.Enums.Weapons;

namespace Game.Weapon.Animations
{
    [RequireComponent(typeof(Animator))]
    public class GunAnimatorController : MonoBehaviour
    {
        public WeaponLogicBase GunLogic;
        public Animator Animator;
        private GunState CurrentState { get; set; }

        public void ChangeState(GunState newStates)
        {
            if (CurrentState == newStates) return;
        
            CurrentState = newStates;

            Animator.CrossFade(newStates.ToString(), 0);
        }

        private void Update()
        {
            if(GunLogic.IsReloading)
                ChangeState(GunState.Reload);
            else if(GunLogic.MagazineCurrentAmmo == 0)
                ChangeState(GunState.Empty);
            else
            {
                ChangeState(GunState.Idle);
            }
        }

        private void OnDrawGizmos()
        {
            Handles.color = Color.green;
            Handles.Label(transform.position - Vector3.one * 2, "IsReloading: " + GunLogic.IsReloading);
            
            Handles.color = Color.yellow;
            Handles.Label(transform.position - Vector3.one * 2.5f, "State: " + CurrentState);
        }
    }
}
