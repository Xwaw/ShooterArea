using Interfaces.Entity;
using Interfaces.Weapon;
using UnityEngine;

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
            
            Destroy(gameObject, _lifeTime);
        }
        public bool LaunchProjectile(Vector2 startPos, Vector2 direction, float range, float damage)
        {
            var hit = Physics2D.Raycast(startPos, direction, range);
            
            Debug.Log(damage);
            
            if (hit.collider != null)
            {
                hit.collider.TryGetComponent(out IDamageAble target);
                target?.TakeDamage(damage);

                DrawLine(startPos, hit.point, damage / 70);
            }
            else
            {
                DrawLine(startPos, startPos + direction * range, damage / 70);
            }
            
            return true;
        }
    }
}
