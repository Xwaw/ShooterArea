using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Entities.Player.Input
{
    public class InputController : MonoBehaviour // Gets info about input keyboard
    {
        private PlayerInputActions _inputActions;

        // Movement
        public float MoveInput { get; private set; }
        public bool JumpHeld { get; private set; }
        public bool JumpPressedThisFrame { get; private set; }
        public bool JumpReleasedThisFrame { get; private set; }

        public bool CrouchHeld { get; private set; }
        public bool DodgePressedThisFrame { get; private set; }

        // Mouse / combat
        public bool ShootHeld { get; private set; }
        public bool ShootPressedThisFrame { get; private set; }
        public bool ShootReleasedThisFrame { get; private set; }

        public bool ReloadPressedThisFrame { get; private set; }
        public bool SecondaryHeld { get; private set; }
        public bool SecondaryPressedThisFrame { get; private set; }
        public bool SecondaryReleasedThisFrame { get; private set; }

        public float ScrollInput { get; private set; }
        public Vector2 MousePosition { get; private set; }
        
        public bool UsePressedThisFrame { get; private set; }
        
        public bool DropPressedThisFrame { get; private set; }
        public bool DropHeld { get; private set; }

        private void Awake()
        {
            _inputActions = new PlayerInputActions();
        }

        private void OnEnable()
        {
            _inputActions.Enable();

            // Move
            _inputActions.Player.Move.performed += OnMovePerformed;
            _inputActions.Player.Move.canceled += OnMoveCanceled;

            // Jump
            _inputActions.Player.Jump.started += OnJumpStarted;
            _inputActions.Player.Jump.canceled += OnJumpCanceled;

            // Crouch
            _inputActions.Player.Crouch.started += OnCrouchStarted;
            _inputActions.Player.Crouch.canceled += OnCrouchCanceled;

            // Dodge
            _inputActions.Player.Dodge.performed += OnDodgeStarted;

            // Shoot
            _inputActions.Player.Shoot.started += OnShootStarted;
            _inputActions.Player.Shoot.canceled += OnShootCanceled;

            // Secondary
            _inputActions.Player.Secondary.started += OnSecondaryStarted;
            _inputActions.Player.Secondary.canceled += OnSecondaryCanceled;

            // Reload
            _inputActions.Player.Reload.started += OnReloadStarted;

            // Scroll
            _inputActions.Player.Scroll.performed += OnScrollPerformed;
            _inputActions.Player.Scroll.canceled += OnScrollCanceled;

            // Aim
            _inputActions.Player.Aim.performed += OnAimPerformed;
            _inputActions.Player.Aim.canceled += OnAimCanceled;
            
            // Use
            _inputActions.Player.Use.started += OnUsePerformed;

            _inputActions.Player.Drop.started += OnDropPressedThisFrame;
            
            _inputActions.Player.Drop.performed += OnDropPerformed;
            _inputActions.Player.Drop.canceled += OnDropCancelled;
        }

        private void OnDisable()
        {
            // Move
            _inputActions.Player.Move.performed -= OnMovePerformed;
            _inputActions.Player.Move.canceled -= OnMoveCanceled;

            // Jump
            _inputActions.Player.Jump.started -= OnJumpStarted;
            _inputActions.Player.Jump.canceled -= OnJumpCanceled;

            // Crouch
            _inputActions.Player.Crouch.started -= OnCrouchStarted;
            _inputActions.Player.Crouch.canceled -= OnCrouchCanceled;

            // Dodge
            _inputActions.Player.Dodge.performed -= OnDodgeStarted;
        
            // Shoot
            _inputActions.Player.Shoot.started -= OnShootStarted;
            _inputActions.Player.Shoot.canceled -= OnShootCanceled;

            // Secondary
            _inputActions.Player.Secondary.started -= OnSecondaryStarted;
            _inputActions.Player.Secondary.canceled -= OnSecondaryCanceled;

            // Reload
            _inputActions.Player.Reload.started -= OnReloadStarted;

            // Scroll
            _inputActions.Player.Scroll.performed -= OnScrollPerformed;
            _inputActions.Player.Scroll.canceled -= OnScrollCanceled;

            // Aim
            _inputActions.Player.Aim.performed -= OnAimPerformed;
            _inputActions.Player.Aim.canceled -= OnAimCanceled;
            
            _inputActions.Player.Use.started -= OnUsePerformed;
            
            _inputActions.Player.Drop.started -= OnDropPressedThisFrame;
            
            _inputActions.Player.Drop.performed -= OnDropPerformed;
            _inputActions.Player.Drop.canceled -= OnDropCancelled;

            _inputActions.Disable();
        }

        private void LateUpdate()
        {
            JumpPressedThisFrame = false;
            JumpReleasedThisFrame = false;

            ShootPressedThisFrame = false;
            ShootReleasedThisFrame = false;

            ReloadPressedThisFrame = false;

            SecondaryPressedThisFrame = false;
            SecondaryReleasedThisFrame = false;

            UsePressedThisFrame = false;
            
            DodgePressedThisFrame = false;
            
            DropPressedThisFrame = false;

            ScrollInput = 0f;
        }

        private void OnMovePerformed(InputAction.CallbackContext ctx)
        {
            MoveInput = ctx.ReadValue<float>();
        }

        private void OnMoveCanceled(InputAction.CallbackContext ctx)
        {
            MoveInput = 0f;
        }

        private void OnJumpStarted(InputAction.CallbackContext ctx)
        {
            JumpHeld = true;
            JumpPressedThisFrame = true;
        }

        private void OnJumpCanceled(InputAction.CallbackContext ctx)
        {
            JumpHeld = false;
            JumpReleasedThisFrame = true;
        }

        private void OnCrouchStarted(InputAction.CallbackContext ctx)
        {
            CrouchHeld = true;
        }

        private void OnCrouchCanceled(InputAction.CallbackContext ctx)
        {
            CrouchHeld = false;
        }

        private void OnDodgeStarted(InputAction.CallbackContext ctx)
        {
            DodgePressedThisFrame = true;
        }

        private void OnShootStarted(InputAction.CallbackContext ctx)
        {
            ShootHeld = true;
            ShootPressedThisFrame = true;
        }

        private void OnShootCanceled(InputAction.CallbackContext ctx)
        {
            ShootHeld = false;
            ShootReleasedThisFrame = true;
        }

        private void OnSecondaryStarted(InputAction.CallbackContext ctx)
        {
            SecondaryHeld = true;
            SecondaryPressedThisFrame = true;
        }

        private void OnSecondaryCanceled(InputAction.CallbackContext ctx)
        {
            SecondaryHeld = false;
            SecondaryReleasedThisFrame = true;
        }

        private void OnReloadStarted(InputAction.CallbackContext ctx)
        {
            ReloadPressedThisFrame = true;
        }

        private void OnScrollPerformed(InputAction.CallbackContext ctx)
        {
            ScrollInput = ctx.ReadValue<Vector2>().y;
        }

        private void OnScrollCanceled(InputAction.CallbackContext ctx)
        {
            ScrollInput = 0f;
        }

        private void OnAimPerformed(InputAction.CallbackContext ctx)
        {
            MousePosition = ctx.ReadValue<Vector2>();
        }

        private void OnAimCanceled(InputAction.CallbackContext ctx)
        {
            MousePosition = Vector2.zero;
        }
        
        private void OnUsePerformed(InputAction.CallbackContext ctx)
        {
            UsePressedThisFrame = true;
        }

        private void OnDropPerformed(InputAction.CallbackContext ctx)
        {
            DropHeld = true;
        }
        private void OnDropCancelled(InputAction.CallbackContext ctx)
        {
            DropHeld = false;
        }

        private void OnDropPressedThisFrame(InputAction.CallbackContext ctx)
        {
            DropPressedThisFrame = true;
        }
    }
}