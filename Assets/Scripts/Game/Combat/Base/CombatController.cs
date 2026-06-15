using Game.Entities.Player.Input;
using Game.Systems.Inventory;
using UnityEngine;

namespace Game.Combat.Base
{
    public class CombatController : MonoBehaviour
    {
        [SerializeField] private CombatLogic _combatLogic;
        
        public void HandleInput(InputController input)
        {
            if (input.ShootPressedThisFrame)
            {
                _combatLogic.AttackStart();
            }

            if (input.ShootHeld)
            {
                _combatLogic.AttackUpdate();
            }

            if (input.ShootReleasedThisFrame)
            {
                _combatLogic.AttackEnd();
            }
        }
    }
}
