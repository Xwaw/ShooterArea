using System.Collections.Generic;
using System.Linq;
using Game.EffectStatus.EffectsLogics;
using Game.Entities.Base;
using UnityEditor;
using UnityEngine;

namespace Game.EffectStatus
{
    public class EffectController : MonoBehaviour
    {
        
        [SerializeField] private float _effectTick = 0.2f;
        private List<EffectStatusBase> _effects = new List<EffectStatusBase>();

        private float _tickTimer;

        private void Awake()
        {
            AddEffect(new FreezeEffect(1, 10));
            AddEffect(new EffectsLogics.InvisibilityRender(1, 10));
        }
        
        private void Update()
        {
           TickTimer();
           UpdateDuration();
        }

        private void TickTimer()
        {
            if (_effects.Count <= 0) return;
            
            _tickTimer += Time.deltaTime;

            if (!(_tickTimer >= _effectTick)) return;
            
            _tickTimer = 0;
            
            foreach (var effect in _effects)
            {
                effect.OnTick();
            }
        }

        private void UpdateDuration()
        {
            if(_effects.Count == 0) return;
            
            for (int i = _effects.Count - 1; i >= 0; i--)
            {
                _effects[i].OnUpdateDuration();

                if (_effects[i].Expired)
                    _effects.RemoveAt(i);
            }
        }

        public void RemoveEffect(EffectStatusBase effect)
        {
            if(!_effects.Contains(effect)) return;
            
            _effects.Remove(effect);
        }

        public void AddEffect(EffectStatusBase effect)
        {
            if (_effects.Contains(effect)) return;
            effect.OnApply(gameObject);
            
            Debug.Log("is");
            
            _effects.Add(effect);
            
            Debug.Log(_effects.Count);
        }

        private void OnDrawGizmos()
        {
            Handles.Label(transform.position + Vector3.up * 2, "Tick: " + _tickTimer);
        }
    }
}
