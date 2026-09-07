using UnityEngine;

namespace Game.Entities.Logic.Components
{
    public abstract class AttackComponent : MonoBehaviour
    {
        public float Damage;
        public float AttackSpeed;

        public abstract void Start();
        public abstract void Tick();
        public abstract void Exit();
    }
}