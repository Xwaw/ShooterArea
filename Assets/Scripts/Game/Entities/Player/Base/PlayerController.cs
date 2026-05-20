using Game.Entities.Base;
using Game.Entities.Player.Input;
using Game.Entities.Player.Movement;
using Game.Systems.Inventory;
using Game.Weapon.Base;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Entities.Player.Main
{
    public class PlayerController : MonoBehaviour // Set behaviour for every player input
    {
        [SerializeField] private InputController _inputController;
        [SerializeField] private WeaponController _weaponController;
        [SerializeField] private MovementLogic _movementLogic;
        
        [SerializeField] private WeaponInventory _weaponInventory;

        private void Awake()
        {
            _weaponInventory.OnWeaponChanged += _weaponController.HandleScroll;
        }

        private void OnDestroy()
        {
            _weaponInventory.OnWeaponChanged -= _weaponController.HandleScroll;
        }

        private void Update()
        {
            _weaponController.HandleInput(_inputController);
            
            if(_inputController.ScrollInput != 0)
                _weaponInventory.Scroll(_inputController.ScrollInput);
        }

        private void FixedUpdate()
        {
            _movementLogic.Move(_inputController.MoveInput);
            
            if(_inputController.JumpHeld)
                _movementLogic.Jump();
        }
    }
}
