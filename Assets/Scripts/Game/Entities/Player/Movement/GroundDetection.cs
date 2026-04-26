using UnityEngine;

namespace Game.Entities.Player.Movement
{
    public class GroundDetection : MonoBehaviour // Logic for Jumping
    {
        [SerializeField] private LayerMask _layerMask;
        [SerializeField] private BoxCollider2D _boxCollider2D;
        [SerializeField] private float _detectionRadius;
        [SerializeField] private Transform _groundCheckPosition;

        private Vector2 _boxSize;
        public bool IsGrounded { get; private set; }
        
        private void Check()
        {
            _boxSize = new Vector2(_boxCollider2D.size.x, _detectionRadius);
            IsGrounded = Physics2D.OverlapBox(_groundCheckPosition.position, _boxSize, 0, _layerMask);
        }

        private void Update()
        {
            Check();
        }

        public void OnDrawGizmos()
        {
            if (_groundCheckPosition == null)
                return;

            Gizmos.color = IsGrounded ? Color.green : Color.red;
            Gizmos.DrawCube(_groundCheckPosition.position, _boxSize);
        }
    }
}