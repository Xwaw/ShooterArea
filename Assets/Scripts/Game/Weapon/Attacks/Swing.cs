using Game.Core;
using Game.Systems.AttacksPooling;
using Game.Systems.ObjectPooling;
using Interfaces.Entity;
using Interfaces.Weapon;
using UnityEngine;
using UnityEngine.Pool;
using Variables.StringEnums.Attack;

namespace Game.Weapon.Attacks
{
    public class Swing: MonoBehaviour, IAttack
    {
        private AttackContext _context;
        
        public bool ActiveAttack(AttackContext context)
        {
            _context = context;
            
            var hits = Physics2D.OverlapBoxAll(context.HitMarker.position, Vector2.one * context.Range, context.HitMarker.eulerAngles.z);
            
            if (hits.Length > 0)
            {
                foreach (var hitObject in hits)
                {
                    if (!hitObject.CompareTag("Enemy")) continue;

                    hitObject.gameObject.TryGetComponent(out IHealth victim);

                    if (victim == null) continue;

                    victim.TakeDamage(context.Damage);
                }
            }
            
            ObjectPoolManager.Instance.ReturnToPool(gameObject);

            return true;
        }
        
        private void OnDrawGizmos()
        {
            if (_context == null) return;

            Gizmos.color = Color.red;

            var rotationMatrix = Matrix4x4.TRS(
                _context.HitMarker.position,
                Quaternion.Euler(0, 0, _context.HitMarker.eulerAngles.z),
                Vector3.one
            );

            Gizmos.matrix = rotationMatrix;

            Gizmos.DrawWireCube(
                Vector3.zero,
                Vector3.one * _context.Range
            );
        }
    }
}