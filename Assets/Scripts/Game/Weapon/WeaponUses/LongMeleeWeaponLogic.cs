using System;
using System.Collections.Generic;
using Game.Core;
using Game.Systems.AttacksPooling;
using Game.Systems.ObjectPooling;
using Game.Weapon.Animations;
using Game.Weapon.Base;
using Interfaces.Entity;
using Interfaces.Weapon;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Variables.Enums.Weapons;
using Variables.StringEnums.Attack;

namespace Game.Weapon.WeaponUses
{
    public class LongMeleeWeaponLogic : MeleeWeaponLogicBase
    {
        [SerializeField] private MeleeAnimatorController _animator;
        private int _combo;
        private List<MeleeState> _listAttacks = new()
        {
            MeleeState.Attack1, MeleeState.Attack2, MeleeState.Attack3, MeleeState.Attack4
        };
        
        private bool _isNextAttack;
        private bool _isFastAttacking;

        private void HitFrame()
        {
            var swing = ObjectPoolManager.Instance.GetOrInstantiate(_info.BulletPrefab);
            swing.transform.SetPositionAndRotation(transform.position, transform.rotation);
            
            swing.TryGetComponent(out IAttack attack);

            var context = new AttackContext
            {
                StartPosition = swing.transform.position,
                Damage = (_info.Damage) + (_combo * _info.MaxMultiplier),
                Range = _info.Range,
                HitMarker = _attackPos,
            };
            
            attack.ActiveAttack(context);
            
            _isNextAttack = true;
        }
        private void OnAttackStart()
        {
            IsAttacking = true;
            _isNextAttack = false;
            _isFastAttacking = false;
        }
        private void OnAttackEnd()
        {
            _isNextAttack = false;
            IsAttacking = false;
            _isFastAttacking = false;
            _combo = 0;
        }

        private void Awake()
        {
            _animator.OnHitFrame += HitFrame;
            _animator.OnFrameStart += OnAttackStart;
            _animator.OnFrameEnd += OnAttackEnd;
        }

        public override void StartFire()
        {
            if (IsAttacking && !_isNextAttack)
            {
                _isFastAttacking = true;
                return;
            }

            _animator.ChangeState(_listAttacks[_combo]);

            if (!_isFastAttacking)
            {
                if (_combo < 3)
                    _combo += 1;
                else
                    _combo = 0;
            }
            else
            {
                if (_combo < 1)
                    _combo += 1;
                else
                    _combo = 0;
            }
        }

        public override void UpdateFire() { }

        public override void StopFire() { }

        public override void TryReload() { }

        private void OnDrawGizmos()
        {
            Handles.Label(transform.position, _combo.ToString());
            Handles.Label(transform.position - Vector3.down, _isNextAttack.ToString());
        }
    }
}