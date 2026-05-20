using Enums;
using Game.Weapon.Base;
using Interfaces.Weapon;
using UnityEngine;
using Variables.Enums.Weapons;
using Variables.StringEnums.Attack;
using Random = UnityEngine.Random;

namespace Game.Weapon.WeaponUses
{
    public class SemiWeaponLogic : WeaponLogicBase
    {
        public override void StartFire()
        {
            if(!CanFire()) return;
            
            ConsumeAmmoAndSetCooldown();
            
            var startPos = _barrelPos.position;
            var currentRecoil = Random.Range(-(_info.Spread / 2), _info.Spread / 2);
            var spread = Vector3.up * currentRecoil;
            
            var direction = (transform.right + spread).normalized;
            var lineBullet = Instantiate(_info.BulletPrefab, startPos, Quaternion.identity);

            lineBullet.TryGetComponent(out IAttack attack);

            var attackContext = new AttackContext
            {
                StartPosition = startPos,
                Direction = direction,
                Damage = _info.Damage,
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
