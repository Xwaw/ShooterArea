using Game.Entities.Player.Input;
using Game.Entities.Player.Movement;
using UnityEngine;

namespace Game.Entities.Player.Graphics
{
    public class RenderLogic : MonoBehaviour
    {
        private MovementLogic _movementLogic;
        private InputController _inputController;
        public void Awake()
        {
            var foot = GameObject.Find("GroundDetection");
            _movementLogic = foot.GetComponent<MovementLogic>();
            _inputController = GetComponentInParent<InputController>();
        }
        public void Update()
        {
            UpdateDirection();
        }

        private void UpdateDirection()
        {
            //if (_movementLogic.IsCrouching || _movementLogic.IsDodging) return;
            
            switch (_inputController.MoveInput)
            {
                case 0:
                    return;
                case > 0:
                    transform.localScale = new Vector3(1, 1, 1);
                    break;
                case < 0:
                    transform.localScale = new Vector3(-1, 1, 1);
                    break;
            }
        }
    }
}