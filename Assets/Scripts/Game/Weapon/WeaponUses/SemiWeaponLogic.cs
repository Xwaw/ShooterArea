using System;
using Enums;
using Game.Core;
using Game.Systems.AttacksPooling;
using Game.Systems.ObjectPooling;
using Game.Weapon.Base;
using Interfaces.Systems;
using Interfaces.Weapon;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR;
using Variables.Enums.Weapons;
using Variables.StringEnums.Attack;
using Random = UnityEngine.Random;

namespace Game.Weapon.WeaponUses
{
    public class SemiWeaponLogic : WeaponLogicBase
    {
        [SerializeField] CinemachineImpulseSource _impulseSource;

        private void Start()
        {
            WeaponShot += HandleImpulse;
        }
        private void OnDestroy()
        {
            WeaponShot -= HandleImpulse;
        }

        private void HandleImpulse()
        {
            _impulseSource.GenerateImpulse();
        }

        public override void StartFire()
        {
            if(!CanFire()) return;
            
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
                Damage = _info.Damage + _stats.Damage,
                Range = _info.Range
            };

            attack.ActiveAttack(attackContext);

            InvokeOnShot();
        }

        public override void UpdateFire() {}

        public override void StopFire()
        {
            if(MagazineCurrentAmmo == 0)
                TryReload();
        }
    }
}
