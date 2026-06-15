using Game.Combat.Base;
using Game.Entities.Player.Input;
using Game.Systems.Inventory;
using Game.Weapon.Base;
using UnityEngine;

namespace Game.Entities.Player.Attack
{
    public class AttackManager : MonoBehaviour
    {
        [SerializeField] private WeaponInventory _inventory;
        public CombatController CombatController;
        public WeaponController WeaponController;

        private bool _usingWeapons;

        public void UpdateAttackManager(InputController inputController)
        {
            bool useWeapons = _inventory != null && _inventory.Slots.Count > 0;

            if (_usingWeapons != useWeapons)
            {
                _usingWeapons = useWeapons;

                WeaponController.gameObject.SetActive(_usingWeapons);
                CombatController.gameObject.SetActive(!_usingWeapons);
            }

            if (_usingWeapons)
                WeaponController.HandleInput(inputController);
            else
                CombatController.HandleInput(inputController);
        }
    }
}
