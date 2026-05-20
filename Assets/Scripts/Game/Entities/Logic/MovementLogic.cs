using System.Collections;
using UnityEngine;

namespace Game.Entities.Player.Movement
{
    public class MovementLogic : MonoBehaviour // Logic movement for PlayerController
    {
        [SerializeField] private Rigidbody2D _rigidbody;
        [SerializeField] private GroundDetection _groundDetection;

        [SerializeField] private float _speed;
        [SerializeField] private float _jumpForce;
        
        public bool IsGrounded => _groundDetection.IsGrounded;
        public bool IsMoving => Mathf.Abs(_rigidbody.linearVelocity.x) > 0.1;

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

        public void Move(float input)
        {
            _rigidbody.linearVelocity = new Vector2(_speed * input, _rigidbody.linearVelocity.y );
        }

        public void Jump()
        {
            if (_groundDetection.IsGrounded)
            {
                _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jumpForce);
            }
        }
    }
}
