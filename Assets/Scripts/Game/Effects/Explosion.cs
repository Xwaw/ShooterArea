using System;
using Game.Entities.Base;
using Interfaces.Entity;
using UnityEngine;

namespace Game.Effects
{
    public class Explosion : MonoBehaviour
    {
        [SerializeField] private float _damage;
        [SerializeField] private float _radius;

        private float _lifeTime = 5f;

        private void Awake()
        {
            transform.localScale = Vector3.one * _radius;
        }

        private void Start()
        {
            var hits = Physics2D.OverlapCircleAll(transform.position, _radius);

            foreach (var hit in hits)
            {
                if (hit.TryGetComponent(out IDamageAble enemy))
                {
                    enemy.TakeDamage(_damage);
                }
            }

            Destroy(gameObject, _lifeTime);
        }
    }
}