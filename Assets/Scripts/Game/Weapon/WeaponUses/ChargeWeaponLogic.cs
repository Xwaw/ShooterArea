using Game.Weapon.Base;
using Interfaces.Weapon;
using UnityEngine;

namespace Game.Weapon.WeaponUses
{
    public class ChargeWeaponLogic : WeaponLogicBase
    {
        [SerializeField] private float _chargeTime;
        private float _chargeLevel;
        
        public override void StartFire()
        {
            return;
        }

        public override void UpdateFire()
        {
            if (_chargeLevel >= _info.MaxMultiplier) return;
            
            _chargeLevel += Time.deltaTime * _chargeTime;
        }

        public override void StopFire()
        {
            if(!CanFire()) return;
            
            if(_chargeLevel <= 1) _chargeLevel = 1;
            
            ConsumeAmmoAndSetCooldown();
            
            var startPos = _barrelPos.position;
            var currentRecoil = Random.Range(-(_info.Spread / 2), _info.Spread / 2);
            var spread = Vector3.up * currentRecoil;
            
            var direction = (transform.right + spread).normalized;
            var lineBullet = Instantiate(_info.BulletPrefab, startPos, Quaternion.identity);

            lineBullet.TryGetComponent(out IAttack attack);
            attack.LaunchProjectile(startPos,  direction, _info.Range * _chargeLevel, _info.Damage * _chargeLevel);
            
            InvokeOnShot();
            
            _chargeLevel = 0;
        }
    }
}