using System.Collections.Generic;
using Game.Combat.Graphics;
using Game.Core;
using Game.Systems.AttacksPooling;
using Game.Weapon.Base;
using Interfaces.Weapon;
using UnityEditor;
using UnityEngine;
using Variables.Enums.Weapons;
using Variables.StringEnums.Attack;

namespace Game.Combat.Base
{
    public class CombatLogic : MonoBehaviour
    {
        [SerializeField] private WeaponInfo _info;
        [SerializeField] private CombatAnimatorController _animator;
        [SerializeField] private CombatAimRender _aimRender;
        [SerializeField] private Transform _attackPos;
        
        private bool _isNextAttack;
        public bool IsAttacking;

        private void Hit()
        {
            var swing = GameBootstrap.AttacksFactory.GetAttack(AttacksFactory.ObjectType.Swing);
            swing.TryGetComponent(out IAttack attack);
            
            var context = new AttackContext
            {
                StartPosition = swing.transform.position,
                Damage = (_info.Damage) + (1 * _info.MaxMultiplier),
                Range = _info.Range,
                HitMarker = _attackPos,
            };

            attack.ActiveAttack(context);

            _isNextAttack = false;
        }

        private void OnAttackStart()
        {
            IsAttacking = true;
        }

        private void OnAttackEnd()
        {
            IsAttacking = false;
        }

        private void Awake()
        {
            _animator.OnHitFrame += Hit;
            _animator.OnFrameStart += OnAttackStart;
            _animator.OnFrameEnd += OnAttackEnd;
        }

        public void AttackStart()
        {
            _aimRender.SetRotationAim();
            _animator.ChangeState(MeleeState.Attack1);
        }

        public void AttackUpdate()
        {
            
        }

        public void AttackEnd()
        {
            
        }

        private void OnDrawGizmos()
        {
            Handles.Label(transform.position - Vector3.one * 2, IsAttacking.ToString());
        }
    }
}