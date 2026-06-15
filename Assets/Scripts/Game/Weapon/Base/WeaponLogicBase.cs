using System;
using Enums;
using Game.Entities.Base;
using Game.Systems.AttacksPooling;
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
        [SerializeField] protected Transform _attackPos;
        
        protected StatsController _stats;
        public event Action WeaponShot;

        public int CurrentAmmo { get; private set; } = 500;
        public int MagazineCurrentAmmo { get; private set;}
        private float _nextFireTime;

        public Transform AttackStart => _attackPos;
        public WeaponInfo Info => _info;

        public bool IsReloading {get; private set;}
        private float _reloadTimer;

        private void Awake()
        {
            _stats = GetComponentInParent<StatsController>();
        }

        private void Update()
        {
            if (!IsReloading) return;
            
            _reloadTimer -= Time.deltaTime;

            if (!(_reloadTimer <= 0f)) return;
            
            IsReloading = false;
            _reloadTimer = 0;

            FinishReload();
        }

        public virtual void TryReload()
        {
            if(IsReloading) return;
            
            if (CurrentAmmo <= 0) return;

            _reloadTimer = _info.ReloadTime;
            IsReloading = true;
        }

        private void FinishReload()
        {
            var toReload = Mathf.Min(
                _info.MagazineCapacity - MagazineCurrentAmmo, 
                CurrentAmmo
            );
            MagazineCurrentAmmo += toReload;
            CurrentAmmo -= toReload;
        }
        
        public abstract void StartFire();
        public abstract void UpdateFire();
        public abstract void StopFire();

        protected bool CanFire()
        {
            return Time.time >= _nextFireTime && MagazineCurrentAmmo > 0 && !IsReloading;
        }

        protected void InvokeOnShot()
        {
            WeaponShot?.Invoke();
        }

        protected void ConsumeAmmoAndSetCooldown()
        {
            _nextFireTime = Time.time + (1f / (_info.FireRate + _stats.AttackSpeed * _stats.AttackSpeedMultiplier));
            MagazineCurrentAmmo--;
        }
    }
}