using System;
using System.Collections.Generic;
using Game.Entities.Base;
using Interfaces.Systems;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

namespace Game.Systems.ObjectPooling
{
    public class ObjectPoolManager : MonoBehaviour
    {
        public static ObjectPoolManager Instance { get; private set; }

        private class PoolData
        {
            public Stack<GameObject> Instances;
        }
        
        private Dictionary<GameObject, PoolData> _objectPools = new();
        private Dictionary<GameObject, PoolData> _instanceToPool = new();

        private void Awake()
        {
            Instance = this;
        }

        public GameObject GetOrInstantiate(GameObject prefab)
        {
            if (prefab == null) return null;
            
            if(!_objectPools.TryGetValue(prefab, out var pool)) _objectPools.Add(prefab, pool = new PoolData
            {
                Instances = new Stack<GameObject>()
            });
            
            var currentObject = pool!.Instances.Count == 0 ? Instantiate(prefab) : pool.Instances.Pop();

            if (currentObject.TryGetComponent(out HealthController healthtest))
            {
                Debug.Log($"Po popie: {healthtest.IsDead}");
            }

            if (currentObject == null) return null;
            
            currentObject.SetActive(true);
            
            if (currentObject.TryGetComponent(out HealthController healthtest2))
            {
                Debug.Log($"Po SetActive: {healthtest2.IsDead}");
            }

            
            _instanceToPool.TryAdd(currentObject, pool);
            
            if (currentObject.TryGetComponent(out IObjectPooling objectPool))
            {
                objectPool.OnSpawn();
                Debug.Log(gameObject.GetInstanceID());
            }
            
            if (currentObject.TryGetComponent(out HealthController health))
            {
                Debug.Log($"Po OnSpawn: {health.IsDead}");
            }
            
            return currentObject;
        }

        public void ReturnToPool(GameObject instance)
        {
            if (instance == null) return;
            
            var pool = _instanceToPool[instance];
            
            if (instance.TryGetComponent(out IObjectPooling objectPool))
                objectPool.OnReturn();
            
            instance.SetActive(false);
            
            pool.Instances.Push(instance);
        }

        private void OnDrawGizmos()
        {
            var offset = Vector3.up * 0.5f;
            foreach (var pool in _objectPools)
            {
                Handles.Label(transform.position + offset, pool.Key + ": "  + pool.Value.Instances.Count);
                offset += Vector3.up * 0.5f;
            }
        }
    }
}
