using Game.Entities.Base;
using Unity.Mathematics.Geometry;
using UnityEngine;

namespace Game.EffectStatus.EffectsLogics
{
    public class BurnEffect : EffectStatusBase
    {
        private HealthController _healthController;
        private StatsController _statsController;
        private float _damage = 5;
        public BurnEffect(int level, float duration) : base(level, duration) { }

        public override void OnTick()
        {
            _healthController.TakeDamage(_damage);
        }

        public override void OnApply(GameObject target)
        {
            _healthController = target.GetComponent<HealthController>();
            _statsController = target.GetComponent<StatsController>();
            
            var finalDamage = _damage + Level;
            finalDamage -= _statsController.Defence;

            _damage = Mathf.Max(finalDamage, 1);
            
            Debug.Log(_healthController.gameObject.name + " damage: " + _damage);
        }
    }
}