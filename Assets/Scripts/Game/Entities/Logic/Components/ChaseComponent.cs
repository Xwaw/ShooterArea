using Game.Entities.Player.Movement;
using UnityEngine;

namespace Game.Entities.Logic.Components
{
    public abstract class ChaseComponent : MonoBehaviour
    {
        public float ViewDistance;
        public float AttackDistance;
        public MovementLogic MovementLogic;
        public abstract void HandleChase();
        
        public abstract void StopChase();
    }
}
