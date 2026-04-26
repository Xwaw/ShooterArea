using System;
using UnityEngine;

namespace Game.Core
{
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private ItemRegistry _itemRegistry;
        
        public static GameBootstrap Instance { get; private set; }
        public static ItemRegistry Registry => Instance._itemRegistry;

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
