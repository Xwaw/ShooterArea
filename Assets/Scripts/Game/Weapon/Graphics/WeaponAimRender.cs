using Game.Entities.Player.Input;
using UnityEngine;

namespace Game.Weapon.Graphics
{
    public class WeaponAimRender : MonoBehaviour
    {
        [SerializeField] private InputController _input;
        [SerializeField] private Transform _armPivot;
        [SerializeField] private WeaponRecoilRender _recoil;
        [SerializeField] private Camera _camera;

        private void Update()
        {
            var mousePos = _camera.ScreenToWorldPoint(_input.MousePosition);
            var direction = mousePos - _armPivot.position;

            Aim(direction);
            Flip(direction);
        }

        private void Aim(Vector3 direction)
        {
            var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            angle += _recoil.CurrentRecoil;

            _armPivot.rotation = Quaternion.Euler(0, 0, angle);
        }

        private void Flip(Vector3 direction)
        {
            _armPivot.localScale = direction.x < 0 
                ? new Vector3(1, -1, 1) 
                : new Vector3(1, 1, 1);
        }
    }
}