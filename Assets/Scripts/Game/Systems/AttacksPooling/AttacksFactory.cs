using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Systems.AttacksPooling
{
    public class AttacksFactory : MonoBehaviour
    {
        public enum ObjectType{
            Rocket, Swing, BulletLine, LaserBeam, ExplosionEffect
        }

        [Serializable]
        private class PoolData
        {
            public ObjectType Type;
            public GameObject Prefab;
            
            [HideInInspector] public Stack<GameObject> Pool = new Stack<GameObject>();
        }
        
        [SerializeField]
        private List<PoolData> _listPools = new();
        private Dictionary<ObjectType, PoolData> _dictionaryPools;

        private void Awake()
        {
            _dictionaryPools = new Dictionary<ObjectType, PoolData>();
            foreach (var pool in _listPools)
            {
                _dictionaryPools.Add(pool.Type, pool);
            }
        }

        public GameObject GetAttack(ObjectType type)
        {
            var pool = _dictionaryPools[type];

            var currentObject = pool.Pool.Count == 0 ? Instantiate(pool.Prefab) : pool.Pool.Pop();
            
            currentObject.SetActive(true);
            
            return currentObject;
        }

        public void ReturnObject(ObjectType type, GameObject currentObject)
        {
            var pool = _dictionaryPools[type];
            currentObject.SetActive(false);
            pool.Pool.Push(currentObject);
        }
    }
}