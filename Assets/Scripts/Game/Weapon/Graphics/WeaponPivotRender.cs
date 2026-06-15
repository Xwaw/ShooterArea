using System;
using Game.Entities.Player.Input;
using Game.Systems.Inventory;
using Game.Systems.WeaponSpawner;
using Game.Weapon.Base;
using Interfaces.Weapon;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Weapon.Graphics
{
    public class WeaponPivotRender : MonoBehaviour
    {
        [SerializeField] private Transform _armPivot;
        [SerializeField] private WeaponController _weaponController;
        
        private Transform _weaponPos;
        
        private bool _canShoot;

        private void Start()
        {
            _weaponController.OnWeaponChanged += SetCurrentWeaponPivot;
        }

        private void SetCurrentWeaponPivot(WeaponEntry currentWeapon)
        {
            _weaponPos = currentWeapon.Instance.transform;
        }
        
        private void Update()
        {
            if (_weaponPos == null) return;

            _weaponPos.position = _armPivot.position;
            _weaponPos.rotation = _armPivot.rotation;
            _weaponPos.localScale = _armPivot.localScale;
        }
    }
}