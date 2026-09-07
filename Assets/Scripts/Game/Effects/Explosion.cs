using System;
using System.Collections;
using Game.Entities.Base;
using Game.Systems.ObjectPooling;
using Interfaces.Entity;
using Interfaces.Systems;
using UnityEngine;

namespace Game.Effects
{
    public class Explosion : MonoBehaviour
    {
        [SerializeField] private float _damage;
        [SerializeField] private float _radius;
        
        [SerializeField] private float lifeTime = 3f;
        private void Awake()
        {
            transform.localScale = Vector3.one * _radius;
            
            gameObject.SetActive(false);
        }

        private IEnumerator ReturnExplosion()
        {
            yield return new WaitForSeconds(lifeTime);
            
            ObjectPoolManager.Instance.ReturnToPool(gameObject);
        }

        public void ActiveExplode(Vector3 position)
        {
            var hits = Physics2D.OverlapCircleAll(position, _radius);

            foreach (var hit in hits)
            {
                if (hit.TryGetComponent(out IHealth enemy))
                {
                    enemy.TakeDamage(_damage);
                }
            }
            
            StartCoroutine(ReturnExplosion());
        }

        public void OnReturn() { }
        
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _radius);

            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(transform.position, _radius / 2);
        }
    }
}