using System;
using System.Collections;
using Game.Core;
using Game.Systems.AttacksPooling;
using Interfaces.Entity;
using Interfaces.Weapon;
using UnityEngine;
using Variables.StringEnums.Attack;

namespace Game.Weapon.Attacks
{
    public class DirectionProjectile : MonoBehaviour, IAttack
    {
        [SerializeField] private GameObject _explosiveEffect;
        [SerializeField] private float _projectileSpeed;
        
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
            
            StartCoroutine(RocketLife(context.Range / _projectileSpeed));

            return true;
        }

        private void OnTriggerEnter2D(Collider2D hit)
        {
            _rigidbody.linearVelocity = Vector2.zero;
            _explosiveEffect.SetActive(true);
            StartCoroutine(ExplosiveEffect(3));
        }

        private IEnumerator RocketLife(float time)
        {
            yield return new WaitForSeconds(time);
            
            _explosiveEffect.SetActive(false);
            
            GameBootstrap.AttacksFactory.ReturnObject(AttacksFactory.ObjectType.Rocket, gameObject);
        }

        private IEnumerator ExplosiveEffect(float time)
        {
            _explosiveEffect.SetActive(true);
            yield return new WaitForSeconds(time);
            
            _explosiveEffect.SetActive(false);
            
            GameBootstrap.AttacksFactory.ReturnObject(AttacksFactory.ObjectType.Rocket, gameObject);
        }
    }
}