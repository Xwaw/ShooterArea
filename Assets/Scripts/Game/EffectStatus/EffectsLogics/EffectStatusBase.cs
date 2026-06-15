using UnityEngine;

namespace Game.EffectStatus.EffectsLogics
{
    public abstract class EffectStatusBase
    {
        public float Duration;
        public int Level;

        public bool Expired;

        private float _timer;
        
        public void OnUpdateDuration()
        {
            if (Expired) return;
            
            _timer += Time.deltaTime;

            if (!(_timer >= Duration)) return;
            
            _timer = 0;
            OnExpired();

            Expired = true;
        }

        public EffectStatusBase(int level, float duration)
        {
            Level = level;
            Duration = duration;
        }
        public abstract void OnTick();

        public abstract void OnApply(GameObject target);
        protected virtual void OnExpired()
        {
            Debug.Log("Expired");
        }
    }
}