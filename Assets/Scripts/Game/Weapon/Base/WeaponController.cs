using System;
using System.Collections.Generic;
using Enums;
using Game.Entities.Base;
using Game.Entities.Player.Input;
using Game.Systems.Camera;
using Game.Systems.Inventory;
using Game.Systems.WeaponSpawner;
using Game.Weapon.Graphics;
using Interfaces.Weapon;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

namespace Game.Weapon.Base
{
    public class WeaponController : MonoBehaviour // Logic Weapons Uses for PlayerController
    {
        [SerializeField] private WeaponSpawner _weaponSpawner;
        [SerializeField] private CameraAim _cameraAim;
        [SerializeField] private HealthController _healthController; // IT'S ONLY FOR CREATE FEATURE. IN FUTURE TO DELETE
        public WeaponEntry ActiveWeapon { get; private set; }
        
        public event Action<WeaponEntry> OnWeaponChanged;
        public void HandleInput(InputController input)
        {
            if (ActiveWeapon == null || _healthController.IsDead) return;
            
            if (input.ShootPressedThisFrame) 
                StartFire();
                
            if (input.ShootHeld) 
                UpdateFire();
                
            if (input.ShootReleasedThisFrame) 
                StopFire();
                
            if(input.ReloadPressedThisFrame)
                Reload();
        }

        public void HandleScroll(ItemData currentItem) => UpdateScrolledWeapon(currentItem);
        
        private void UpdateScrolledWeapon(ItemData currentWeapon)
        {
            if (currentWeapon == null) return;

            var entry = _weaponSpawner.GetEntryById(currentWeapon.ID);

            if (entry == null) return;
            if (ActiveWeapon == entry) return;
            
            _cameraAim.IsAiming = entry.WeaponLogic.Info.IsCameraAim;

            ActiveWeapon?.Hide();

            ActiveWeapon = entry;
            entry.Show();
            
            OnWeaponChanged?.Invoke(entry);
        }
        private void StartFire()
        {
            ActiveWeapon?.WeaponLogic.StartFire();
        }
        private void UpdateFire()
        {
            ActiveWeapon?.WeaponLogic.UpdateFire();
        }
        private void StopFire()
        {
            ActiveWeapon?.WeaponLogic.StopFire();
        }

        private void Reload()
        {
            ActiveWeapon?.WeaponLogic.TryReload();
        }
    }
}
