using Enums;
using Game.Entities.Player.Input;
using Game.Weapon.Base;
using Unity.Mathematics.Geometry;
using UnityEditor;
using UnityEngine;

namespace Game.Weapon.Graphics
{
    public class WeaponAimRender : MonoBehaviour
    {
        [SerializeField] private InputController _input;
        [SerializeField] private Transform _armPivot;
        [SerializeField] private WeaponController _weaponController;
        [SerializeField] private WeaponRecoilRender _recoil;

        public bool IsAiming { get; set; }

        private Camera _camera;

        private void Awake()
        {
            _camera = Camera.main;
        }

        private void Update()
        {
            var weapon = _weaponController.ActiveWeapon;
            
            if (weapon == null) return;

            if (weapon.WeaponLogic.Info.Category != WeaponCategory.Melee && weapon.WeaponLogic is MeleeWeaponLogicBase { IsAttacking: false })
                return;
            
            var mousePos = _camera.ScreenToWorldPoint(_input.MousePosition);
            var direction = mousePos - _armPivot.position;
            
            Flip(direction);
            Aim(direction);
        }

        private void Aim(Vector3 direction)
        {
            var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            angle += _recoil.CurrentRecoil;

            _armPivot.rotation = Quaternion.Euler(0, 0, angle);
        }

        private void Flip(Vector3 direction)
        {
            _armPivot.localScale = direction.x < 0
                ? new Vector3(1, -1, 1)
                : new Vector3(1, 1, 1);
        }
    }
}