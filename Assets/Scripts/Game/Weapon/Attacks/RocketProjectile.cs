using System;
using Interfaces.Entity;
using Interfaces.Weapon;
using UnityEngine;

namespace Game.Weapon.Attacks
{
    public class DirectionProjectile : MonoBehaviour, IAttack
    {
        [SerializeField] private GameObject _explosiveEffect;
        [SerializeField] private float _projectileSpeed = 20f;
        
        private Rigidbody2D _rigidbody;
        
        private GameObject _instance;
        
        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        public bool LaunchProjectile(Vector2 startPos, Vector2 direction, float range, float damage)
        {
            _rigidbody.linearVelocity = direction.normalized * _projectileSpeed;
            
            var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0,0,angle);
            
            Destroy(gameObject, range / _projectileSpeed);

            return true;
        }

        private void OnTriggerEnter2D(Collider2D hit)
        {
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            _instance = Instantiate(_explosiveEffect, transform.position, Quaternion.identity);
            Destroy(_instance, 1f);
        }
    }
}