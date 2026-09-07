using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    [CreateAssetMenu(fileName = "PrefabRegistry", menuName = "Systems/PrefabRegistry")]
    public class PrefabRegistry : ScriptableObject
    {
        [Serializable]
        public class PrefabData
        {
            public int ID;
            public GameObject Prefab;
        }
        
        [SerializeField] private List<PrefabData> Objects = new List<PrefabData>();
        public Dictionary<int, GameObject> Prefabs = new Dictionary<int, GameObject>();

        private void OnEnable()
        {
            Prefabs.Clear();
            
            foreach (var obj in Objects)
            {
                Prefabs.Add(obj.ID, obj.Prefab);
            }
        }
    }
}
