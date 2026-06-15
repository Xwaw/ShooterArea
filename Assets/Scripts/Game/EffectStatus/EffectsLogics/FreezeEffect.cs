using Game.Entities.Base;
using UnityEngine;

namespace Game.EffectStatus.EffectsLogics
{
    public class FreezeEffect : EffectStatusBase
    {
        private StatsController _statsController;
        
        public FreezeEffect(int level, float duration) : base(level, duration) { }

        public override void OnTick() { }

        public override void OnApply(GameObject target)
        {
            _statsController = target.GetComponent<StatsController>();

            _statsController.SpeedMultiplier = 0.5f;
        }

        protected override void OnExpired()
        {
            _statsController.SpeedMultiplier = 1;
        }
    }
}