using Game.Entities.Base;
using Interfaces.Entity;
using Interfaces.Pocket;
using UnityEngine;

namespace Game.Pocket
{
    public class AidKitLogic : MonoBehaviour, IPocket
    {
        [SerializeField] private float _healValue;
        
        public bool Use(GameObject target)
        {
            if (target == null) return false;
            
            target.TryGetComponent(out IHealth userHealth);
            if(userHealth == null) return false;
            
            userHealth.Heal(_healValue);
            return true;
        }
    }
}