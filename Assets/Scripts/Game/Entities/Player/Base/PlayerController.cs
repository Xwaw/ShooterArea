using Game.Entities.Base;
using Game.Entities.Logic;
using Game.Entities.Player.Attack;
using Game.Entities.Player.Input;
using Game.Entities.Player.Movement;
using Game.Systems.Inventory;
using Game.Weapon.Base;
using UnityEngine;

namespace Game.Entities.Player.Base
{
    public class PlayerController : MonoBehaviour // Set behaviour for every player input
    {
        [SerializeField] private InputController _inputController;
        [SerializeField] private AttackManager AttackManager;
        [SerializeField] private MovementLogic _movementLogic;
        
        [SerializeField] private WeaponInventory _weaponInventory;
        [SerializeField] private PacketInventory _packetInventory;
        [SerializeField] private StatsController _stats;
        
        [SerializeField] private HealthController _healthController;

        private void Awake()
        {
            _weaponInventory.OnWeaponChanged += AttackManager.WeaponController.HandleScroll;
        }

        private void OnDestroy()
        {
            _weaponInventory.OnWeaponChanged -= AttackManager.WeaponController.HandleScroll;
        }

        private void Update()
        {
            if (_healthController.IsDead) return;
            
            AttackManager.UpdateAttackManager(_inputController);

            if(_inputController.DropPressedThisFrame)
            {
                Debug.Log("Drop");
                _weaponInventory.DropWeapon();
            }
            
            if(_inputController.ScrollInput != 0)
                _weaponInventory.Scroll(_inputController.ScrollInput);

            if (_inputController.UsePressedThisFrame) 
                _packetInventory.UseItem();
            
            if(_inputController.CrouchHeld)
                _movementLogic.Crouch();
            else
                _movementLogic.StopCrouch();

            if (_inputController.DodgePressedThisFrame)
                _movementLogic.Dodge(_inputController.MoveInput);
        }

        private void FixedUpdate()
        {
            if(_healthController.IsDead) return;
            
            if(!_movementLogic.IsDodging && !_movementLogic.IsCrouching)
                _movementLogic.Move(_inputController.MoveInput);
            
            if(_inputController.JumpHeld)
                _movementLogic.Jump();
        }
    }
}
