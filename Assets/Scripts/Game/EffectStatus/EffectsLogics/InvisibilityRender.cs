using Game.Entities.Base;
using UnityEngine;

namespace Game.EffectStatus.EffectsLogics
{
    public class InvisibilityRender : EffectStatusBase
    {
        private StatsController _statsController;
        
        public InvisibilityRender(int level, float duration) : base(level, duration) { }
        public override void OnTick() { }

        public override void OnApply(GameObject target)
        {
            _statsController = target.GetComponent<StatsController>();

            _statsController.IsInvisible = true;
        }

        protected override void OnExpired()
        {
            base.OnExpired();
            _statsController.IsInvisible = false;
        }
    }
}