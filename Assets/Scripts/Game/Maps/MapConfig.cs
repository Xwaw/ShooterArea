using System.Collections.Generic;
using UnityEngine;

namespace Game.Maps
{
    public class MapConfig : MonoBehaviour
    {
        public List<Transform> EnemiesSpawnPoints =  new List<Transform>();
        public List<Transform> PlayerSpawnPoints = new List<Transform>();
    }
}
