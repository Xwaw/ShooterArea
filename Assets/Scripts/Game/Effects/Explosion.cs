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
        private void Awake()
        {
            transform.localScale = Vector3.one * _radius;
            
            gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            var hits = Physics2D.OverlapCircleAll(transform.position, _radius);

            foreach (var hit in hits)
            {
                if (hit.TryGetComponent(out IHealth enemy))
                {
                    enemy.TakeDamage(_damage);
                }
            }
        }
    }
}