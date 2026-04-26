using System;
using Enums;
using Game.Weapon.Animations;
using Game.Weapon.Graphics;
using Unity.VisualScripting;
using UnityEngine;
using Variables.Enums.Weapons;

namespace Game.Weapon.Base
{
    public abstract class WeaponLogicBase : MonoBehaviour
    {
        [SerializeField] protected WeaponInfo _info;
        [SerializeField] protected Transform _barrelPos;
        [SerializeField] protected WeaponAnimatorController _animator;

        public event Action WeaponShot;

        public int CurrentAmmo { get; protected set; } = 500;
        public int MagazineCurrentAmmo { get; protected set;} 
        protected float _nextFireTime;

        public Transform AttackStart => _barrelPos;

        public virtual void TryReload()
        {
            if (CurrentAmmo <= 0) return;
            
            var toReload = Mathf.Min(
                _info.MagazineCapacity - MagazineCurrentAmmo, 
                CurrentAmmo
            );
            MagazineCurrentAmmo += toReload;
            CurrentAmmo -= toReload;
            
            _animator.ChangeState(WeaponState.Reloading);
        }
        
        public abstract void StartFire();
        public abstract void UpdateFire();
        public abstract void StopFire();

        protected bool CanFire()
        {
            return Time.time >= _nextFireTime && MagazineCurrentAmmo > 0;
        }

        protected void InvokeOnShot()
        {
            WeaponShot?.Invoke();
        }

        protected void ConsumeAmmoAndSetCooldown()
        {
            _nextFireTime = Time.time + (1f / _info.FireRate);
            MagazineCurrentAmmo--;
        }
    }
}