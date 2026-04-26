using Game.Systems.WeaponSpawner;
using Game.Weapon.Base;
using Interfaces.Weapon;
using UnityEngine;

namespace Game.Weapon.Graphics
{
    public class WeaponRecoilRender : MonoBehaviour
    {
        [SerializeField] private float _maxRecoil;
        [SerializeField] private float _recoilRecoverySpeed;
        [SerializeField] private float _recoilPerShot;

        [SerializeField] private WeaponController _weaponController;

        private WeaponLogicBase _currentLogic; 
        private float _recoilValue;

        public float CurrentRecoil => _recoilValue;

        private void Awake()
        {
            _weaponController.OnWeaponChanged += HandleWeaponChanged;
        }

        private void Update()
        {
            RecoverRecoil();
        }

        private void HandleWeaponChanged(WeaponEntry weaponEntry)
        {
            if (_currentLogic != null)
                _currentLogic.WeaponShot -= AddRecoil;

            _currentLogic = weaponEntry.WeaponLogic;

            if (_currentLogic != null)
                _currentLogic.WeaponShot += AddRecoil;
        }

        private void AddRecoil()
        {
            _recoilValue = Mathf.Min(_recoilValue + _recoilPerShot, _maxRecoil);
        }

        private void RecoverRecoil()
        {
            if (_recoilValue <= 0f) return;

            _recoilValue -= _recoilRecoverySpeed * Time.deltaTime;

            if (_recoilValue < 0f)
                _recoilValue = 0f;
        }

        private void OnDestroy()
        {
            _weaponController.OnWeaponChanged -= HandleWeaponChanged;

            if (_currentLogic != null)
                _currentLogic.WeaponShot -= AddRecoil;
        }
    }
}