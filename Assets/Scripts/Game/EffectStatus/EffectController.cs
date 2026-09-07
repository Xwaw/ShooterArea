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
        public List<EffectStatusBase> Effects = new List<EffectStatusBase>();

        private float _tickTimer;

        private void Awake()
        {
        }
        
        private void Update()
        {
           TickTimer();
           UpdateDuration();
        }

        private void TickTimer()
        {
            if (Effects.Count <= 0) return;
            
            _tickTimer += Time.deltaTime;

            if (!(_tickTimer >= _effectTick)) return;
            
            _tickTimer = 0;
            
            foreach (var effect in Effects)
            {
                effect.OnTick();
            }
        }

        private void UpdateDuration()
        {
            if(Effects.Count == 0) return;
            
            for (int i = Effects.Count - 1; i >= 0; i--)
            {
                Effects[i].OnUpdateDuration();

                if (Effects[i].Expired)
                    Effects.RemoveAt(i);
            }
        }

        public void RemoveEffect(EffectStatusBase effect)
        {
            if(!Effects.Contains(effect)) return;
            
            Effects.Remove(effect);
        }

        public void AddEffect(EffectStatusBase effect)
        {
            if (Effects.Contains(effect)) return;
            effect.OnApply(gameObject);
            
            Debug.Log("is");
            
            Effects.Add(effect);
            
            Debug.Log(Effects.Count);
        }

        private void OnDrawGizmos()
        {
            Handles.Label(transform.position + Vector3.up * 2, "Tick: " + _tickTimer);
        }
    }
}
