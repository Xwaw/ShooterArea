using UnityEngine;

namespace Game.Maps
{
    public class ObjectLoaded : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;
        private void Awake()
        {
            _spriteRenderer.enabled = false;
        }
    }
}
