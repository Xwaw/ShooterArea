using Game.Entities.Player.Input;
using UnityEditor;
using UnityEngine;

namespace Game.Entities.Base
{
    public class HurtController : MonoBehaviour
    {
        [SerializeField] private Collider2D _headHitbox;

        private Camera _camera;
        private void Awake()
        {
            _camera = Camera.main;
        }

        public bool IsHeadShot(Vector2 mousePosition, Collider2D hitCollider)
        {
            if (hitCollider != _headHitbox) return false;
            var worldMousePos = _camera.ScreenToWorldPoint(mousePosition);
            return _headHitbox.OverlapPoint(worldMousePos);
        }
    }
}