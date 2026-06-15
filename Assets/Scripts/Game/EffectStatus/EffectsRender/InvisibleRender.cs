using Game.Entities.Base;
using UnityEngine;

namespace Game.EffectStatus.EffectsRender
{
    public class InvisibilityRender : MonoBehaviour
    {
        [SerializeField] private StatsController _statsController;
        [SerializeField] private SpriteRenderer[] _renderers;

        private bool _lastInvisibleState;

        private void Update()
        {
            if (_lastInvisibleState == _statsController.IsInvisible)
                return;

            _lastInvisibleState = _statsController.IsInvisible;

            SetAlpha(_statsController.IsInvisible ? 0.3f : 1f);
        }

        private void SetAlpha(float alpha)
        {
            foreach (var renderer in _renderers)
            {
                var color = renderer.color;
                color.a = alpha;
                renderer.color = color;
            }
        }
    }
}