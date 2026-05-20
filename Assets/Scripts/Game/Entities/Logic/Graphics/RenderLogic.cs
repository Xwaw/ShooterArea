using Game.Entities.Player.Movement;
using UnityEngine;

namespace Game.Entities.Logic.Graphics
{
    public class RenderLogic : MonoBehaviour
    {
        [SerializeField] private MovementLogic _movementLogic;

        private int _facingDirection = 1; 

        private void Update()
        {
            UpdateDirection();
        }

        private void UpdateDirection()
        {
            float direction = _movementLogic.MovingDirection;

            if (direction > 0)
                _facingDirection = 1;
            else if (direction < 0)
                _facingDirection = -1;

            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * _facingDirection;
            transform.localScale = scale;
        }
    }
}