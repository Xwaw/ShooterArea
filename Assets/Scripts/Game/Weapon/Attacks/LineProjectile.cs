using System;
using System.Collections;
using Game.Core;
using Game.Systems.AttacksPooling;
using Interfaces;
using Interfaces.Entity;
using Interfaces.Weapon;
using UnityEngine;
using Variables.StringEnums.Attack;

namespace Game.Weapon.Attacks
{
    public class LineProjectile : MonoBehaviour, IAttack
    {
        [SerializeField] private float _lifeTime;
        private LineRenderer _lineRenderer;

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
        }
        private void DrawLine(Vector2 start, Vector2 end)
        {
            _lineRenderer.enabled = true;
            _lineRenderer.positionCount = 2;
            _lineRenderer.SetPosition(0, start);
            _lineRenderer.SetPosition(1, end);

            StartCoroutine(LifeTime());
        }
        private IEnumerator LifeTime()
        {
            yield return new WaitForSeconds(_lifeTime);

            GameBootstrap.AttacksFactory.ReturnObject(AttacksFactory.ObjectType.BulletLine, gameObject);
        }
        
        public bool ActiveAttack(AttackContext attackContext)
        {
            var hit = Physics2D.Raycast(attackContext.StartPosition, attackContext.Direction, attackContext.Range);
            
            if (hit.collider != null)
            {
                hit.collider.TryGetComponent(out IHealth target);

                if (target != null)
                    target.TakeDamage(attackContext.Damage);

                DrawLine(attackContext.StartPosition, hit.point);
            }
            else
            {
                DrawLine(attackContext.StartPosition, attackContext.StartPosition + attackContext.Direction * attackContext.Range);
            }
            
            return true;
        }
    }
}
