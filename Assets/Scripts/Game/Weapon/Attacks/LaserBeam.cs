using System.Collections;
using Game.Core;
using Game.Systems.AttacksPooling;
using Interfaces.Entity;
using Interfaces.Weapon;
using UnityEngine;
using Variables.StringEnums.Attack;

namespace Game.Weapon.Attacks
{
    public class LaserBeam : MonoBehaviour, IAttack
    {
        [SerializeField] private float _lifeTime;
        private LineRenderer _lineRenderer;

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
        }
        private void DrawLine(Vector2 start, Vector2 end, float lineWidth)
        {
            _lineRenderer.enabled = true;
            _lineRenderer.positionCount = 2;
            _lineRenderer.startWidth = lineWidth;
            _lineRenderer.endWidth = lineWidth;
            _lineRenderer.SetPosition(0, start);
            _lineRenderer.SetPosition(1, end);
            
            StartCoroutine(LifeTime());
        }
        
        private IEnumerator LifeTime()
        {
            yield return new WaitForSeconds(_lifeTime);

            GameBootstrap.AttacksFactory.ReturnObject(AttacksFactory.ObjectType.LaserBeam, gameObject);
        }
        
        public bool ActiveAttack(AttackContext context)
        {
            var hit = Physics2D.Raycast(context.StartPosition, context.Direction, context.Range);
            
            if (hit.collider != null)
            {
                hit.collider.TryGetComponent(out IHealth target);
                target?.TakeDamage(context.Damage);

                DrawLine(context.StartPosition, hit.point, context.Damage / 70);
            }
            else
            {
                DrawLine(context.StartPosition, context.StartPosition + context.Direction * context.Range, context.Damage / 70);
            }
            
            return true;
        }
    }
}
