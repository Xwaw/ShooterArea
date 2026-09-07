using System;
using Game.Core;
using Game.Systems.AttacksPooling;
using Game.Systems.ObjectPooling;
using Game.Weapon.Base;
using Interfaces.Weapon;
using UnityEditor;
using UnityEngine;
using Variables.StringEnums.Attack;
using Random = UnityEngine.Random;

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
            if(!CanFire())
            {
                _chargeLevel = 0;
                return;
            }
            
            if(_chargeLevel <= 1) _chargeLevel = 1;
            
            ConsumeAmmoAndSetCooldown();
            
            var startPos = _attackPos.position;
            var currentRecoil = Random.Range(-(_info.Spread / 2), _info.Spread / 2);
            var spread = Vector3.up * currentRecoil;
            
            var direction = (transform.right + spread).normalized;
            var lineBullet = ObjectPoolManager.Instance.GetOrInstantiate(_info.BulletPrefab);
            lineBullet.transform.position = startPos;
            lineBullet.transform.rotation = Quaternion.identity;

            lineBullet.TryGetComponent(out IAttack attack);
            
            var attackContext = new AttackContext
            {
                StartPosition = startPos,
                Direction = direction,
                Damage = (_info.Damage + _stats.Damage) * _chargeLevel,
                Range = _info.Range,
            };

            attack.ActiveAttack(attackContext);
            
            InvokeOnShot();
            
            _chargeLevel = 0;
        }

        public override void TryReload()
        {
            base.TryReload();
            _chargeLevel = 0;
        }
    }
}