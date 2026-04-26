using Game.Entities.Base;
using Game.Entities.Player.Movement;
using UnityEngine;

namespace Game.Entities.Enemy.Base
{
    public class EnemyController : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private EnemyMovement _enemyMovement; 
        [SerializeField] private HealthController _healthController;

        private void Awake()
        {
            _healthController.OnDeath += Kill;
        }

        private void OnDestroy()
        {
            _healthController.OnDeath -= Kill;
        }
        
        private void FixedUpdate()
        {
            if(_enemyMovement == null) return;
            
            _enemyMovement.MoveTowardsTarget(_target, 2f);
        }

        private void Kill()
        {
            Destroy(gameObject);
        }
    }
}
