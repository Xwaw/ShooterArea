using Interfaces.Entity;
using UnityEngine;

namespace Game.Entities.Base
{
    public class StatsController : MonoBehaviour
    {
        public float Damage;
        public float Defence;
        public float AttackSpeed;

        public float SpeedMultiplier = 1;
        public float AttackSpeedMultiplier = 1;
        public bool IsInvisible;
    }
}
