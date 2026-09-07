using Game.Entities.Base;
using Game.Entities.Player.Movement;
using UnityEngine;

namespace Game.Entities.Logic
{
    public class MovementLogic : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D _rigidbody;
        [SerializeField] private GroundDetection _groundDetection;
        
        [SerializeField] private StatsController _statsController;

        [Header("Run")]
        [SerializeField] private float _acceleration = 25f;
        [SerializeField] private float _maxSpeed = 8f;
        
        [Header("Jump")]
        [SerializeField] private float _jumpForce;
        
        [Header("Dodge")]
        [SerializeField] private float _dodgeCooldown;
        [SerializeField] private float _dodgeDuration;
        [SerializeField] private float _dodgeForce;
        
        // Set Every serialized field variable into public stat.
        
        private float _dodgeDurationTimer;
        private float _dodgeCooldownTimer;
        
        public bool IsGrounded => _groundDetection.IsGrounded;
        public bool IsMoving => Mathf.Abs(InputDirection) > 0.01f && !IsDodging;
        
        public float InputDirection { get; private set; }

        public float MovingDirection
        {
            get
            {
                if (Mathf.Abs(_rigidbody.linearVelocity.x) < 0.1f)
                    return 0;

                return Mathf.Sign(_rigidbody.linearVelocity.x);
            }
        }
        
        public bool IsJumping => _rigidbody.linearVelocity.y > 0 && !_groundDetection.IsGrounded;
        
        public bool IsFalling => _rigidbody.linearVelocity.y < 0 && !_groundDetection.IsGrounded;
        
        public bool IsCrouching { get; private set; }
        
        public bool IsDodging { get; private set; }

        public void Move(float input)
        {
            InputDirection = input;
            
            var targetSpeed = input * _maxSpeed * _statsController.SpeedMultiplier;

            var smoothing =
                1f - Mathf.Exp(-_acceleration * Time.fixedDeltaTime);

            var speed = Mathf.Lerp(
                _rigidbody.linearVelocity.x,
                targetSpeed,
                smoothing);

            _rigidbody.linearVelocity = new Vector2(
                speed,
                _rigidbody.linearVelocity.y);
        }

        public void Velocity(float input)
        {
            InputDirection = input;
            
            var targetSpeed = input * _maxSpeed * _statsController.SpeedMultiplier;
            
            _rigidbody.linearVelocity = new Vector2(targetSpeed, _rigidbody.linearVelocity.y);
        }

        public void Jump()
        {
            if (_groundDetection.IsGrounded && !IsCrouching && !IsDodging)
            {
                _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jumpForce);
            }
        }

        public void StopMove()
        {
            _rigidbody.linearVelocity = Vector2.zero;
        }

        public void Crouch()
        {
            if (!_groundDetection.IsGrounded) return;

            StopMove();
            
            IsCrouching = true;
        }

        public void StopCrouch()
        {
            IsCrouching = false;
        }

        public void Dodge(float input)
        {
            if (!IsGrounded || IsCrouching || input == 0)
                return;
            
            if (IsDodging)
                return;

            if (_dodgeCooldownTimer > 0)
                return;
            
            IsDodging = true;

            _dodgeDurationTimer = _dodgeDuration;
            _dodgeCooldownTimer = _dodgeCooldown;
            
            _rigidbody.linearVelocity = new Vector2(_dodgeForce * input, _rigidbody.linearVelocity.y);
        }

        private void UpdateDodge()
        {
            if (_dodgeCooldownTimer > 0)
            {
                _dodgeCooldownTimer -= Time.deltaTime;

                if (_dodgeCooldownTimer < 0)
                    _dodgeCooldownTimer = 0;
            }

            if (!IsDodging) return;
            
            _dodgeDurationTimer -= Time.deltaTime;

            if (_dodgeDurationTimer <= 0)
                IsDodging = false;
        }

        private void Update()
        {
            UpdateDodge();
        }
    }
}
