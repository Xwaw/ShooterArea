using Game.Entities.Player.Input;
using UnityEngine;

namespace Game.Combat.Graphics
{
    public class CombatAimRender : MonoBehaviour
    {
        [SerializeField] private InputController _input;
        [SerializeField] private Transform _armPivot;

        private Camera _camera;

        private void Awake()
        {
            _camera = Camera.main;
        }
        
        public void SetRotationAim()
        {
            var mousePos = _camera.ScreenToWorldPoint(_input.MousePosition);
            var direction = mousePos - _armPivot.position;

            Aim(direction);
            Flip(direction);
        }
        
        private void Aim(Vector3 direction)
        {
            var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            _armPivot.rotation = Quaternion.Euler(0, 0, angle);
        }

        private void Flip(Vector3 direction)
        {
            _armPivot.localScale = direction.x < 0
                ? new Vector3(1, -1, 1)
                : new Vector3(1, 1, 1);
        }
        
        //Perhaps, its possible to set "parent" gameobject for weapon and combat controller to set every Render as scaleable 
        //Game object -> Holder -> [Weapon, Combat (Graphics every is same)]
    }
}