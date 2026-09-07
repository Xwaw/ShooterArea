using System;
using System.Collections;
using System.Collections.Generic;
using Game.Entities.Base;
using Game.Entities.Enemy;
using Game.Maps;
using Game.Systems.Inventory;
using Game.Systems.ObjectPooling;
using Interfaces.Entity;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Core.GameModes
{
    public class SurvivalLogic : MonoBehaviour
    {
        private enum SurvivalState
        {
            GamePlay, 
            GameOver,
            BreakTime
        }
        
        [SerializeField] private MapConfig _mapConfig;
        
        [SerializeField] private GameObject[] _enemiesPrefabs;
        [SerializeField] private float _breakTime;
        [SerializeField] private ItemData _startWeapon;
        
        [SerializeField] private GameObject _player;
        
        private int _currentWave;
        private bool _isActive;

        private int _aliveEnemies;

        private bool _isNextWave = true;

        private void Start()
        {
            NextWave();

            _player.GetComponent<WeaponInventory>().AddItem(_startWeapon);

            _player.GetComponent<HealthController>().OnDeath += Lose;
        }

        private void RegisterEnemy()
        {
            var enemy = ObjectPoolManager.Instance.GetOrInstantiate(
                _enemiesPrefabs[Random.Range(0, _enemiesPrefabs.Length)]);

            enemy.transform.position =
                _mapConfig.EnemiesSpawnPoints[Random.Range(0, _mapConfig.EnemiesSpawnPoints.Count)].position;
            
            enemy.TryGetComponent(out IHealth health);

            enemy.GetComponent<EnemyController>().Target = _player.transform;

            health.OnDeath += OnEnemyDeath;

            _aliveEnemies++;
        }

        private void OnEnemyDeath()
        {
            _aliveEnemies--;

            if (_aliveEnemies > 0) return;
            
            _currentWave++;

            _isNextWave = true;
            
            NextWave();
        }

        private void Lose()
        {
            Debug.Log("YOU DIED");
        }

        private void NextWave()
        {
            if (!_isNextWave) return;
            if(_player.GetComponent<HealthController>().IsDead) return;
            
            _currentWave++;
            
            for (var i = 0; i < _currentWave; i++)
            {
                RegisterEnemy();
            }
            
            _isNextWave = false;
        }
    }
}
