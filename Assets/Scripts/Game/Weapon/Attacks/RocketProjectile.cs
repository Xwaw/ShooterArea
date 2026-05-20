using System;
using Interfaces.Entity;
using Interfaces.Weapon;
using UnityEngine;
using Variables.StringEnums.Attack;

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

        public bool ActiveAttack(AttackContext context)
        {
            _rigidbody.linearVelocity = context.Direction.normalized * _projectileSpeed;
            
            var angle = Mathf.Atan2(context.Direction.y, context.Direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0,0,angle);
            
            Destroy(gameObject, context.Range / _projectileSpeed);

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