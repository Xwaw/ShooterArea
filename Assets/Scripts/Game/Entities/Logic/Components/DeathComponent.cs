using UnityEngine;

namespace Game.Entities.Logic.Components
{
    public abstract class DeathComponent : MonoBehaviour
    {
        public abstract void HandleDeath();
    }
}