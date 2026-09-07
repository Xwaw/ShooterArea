using System;
using Game.Systems.AttacksPooling;
using UnityEngine;

namespace Game.Core
{
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private PrefabRegistry _prefabRegistry;
        [SerializeField] private ItemRegistry _itemRegistry;
        [SerializeField] private AttacksFactory _attacksFactory;
        public static GameBootstrap Instance { get; private set; }
        public static ItemRegistry Registry => Instance._itemRegistry;
        public static PrefabRegistry PrefabRegistry => Instance._prefabRegistry;

        public static AttacksFactory AttacksFactory => Instance._attacksFactory;
        public void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            
            DontDestroyOnLoad(gameObject);
        }
    }
}
