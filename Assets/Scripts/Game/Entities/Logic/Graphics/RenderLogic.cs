using Game.Entities.Player.Movement;
using UnityEngine;

namespace Game.Entities.Logic.Graphics
{
    public class RenderLogic : MonoBehaviour
    {
        [SerializeField] private MovementLogic _movementLogic;

        public int FacingDirection = 1; 

        private void Update()
        {
            UpdateDirection();
        }

        private void UpdateDirection()
        {
            float direction = _movementLogic.MovingDirection;

            if (direction > 0)
                FacingDirection = 1;
            else if (direction < 0)
                FacingDirection = -1;

            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * FacingDirection;
            transform.localScale = scale;
        }
    }
}