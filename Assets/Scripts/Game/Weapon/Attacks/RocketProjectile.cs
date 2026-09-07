using System;
using System.Collections;
using Game.Core;
using Game.Effects;
using Game.Systems.AttacksPooling;
using Game.Systems.ObjectPooling;
using Interfaces.Entity;
using Interfaces.Systems;
using Interfaces.Weapon;
using UnityEngine;
using UnityEngine.Pool;
using Variables.StringEnums.Attack;
using Object = System.Object;

namespace Game.Weapon.Attacks
{
    public class DirectionProjectile : MonoBehaviour, IAttack, IObjectPooling
    {
        [SerializeField] private float _projectileSpeed;
        private Rigidbody2D _rigidbody;
        private GameObject _explosionPrefab;
        
        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _explosionPrefab = GameBootstrap.PrefabRegistry.Prefabs[4];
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
            ObjectPoolManager.Instance.ReturnToPool(gameObject);
        }

        private IEnumerator RocketLife(float time)
        {
            yield return new WaitForSeconds(time);
            
            ObjectPoolManager.Instance.ReturnToPool(gameObject);
        }

        public void OnSpawn() { }
        public void OnReturn()
        {
            var instance = ObjectPoolManager.Instance.GetOrInstantiate(_explosionPrefab);
            instance.transform.position = transform.position;
            instance.GetComponent<Explosion>().ActiveExplode(transform.position);
        }
    }
}