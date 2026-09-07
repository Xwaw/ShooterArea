using System;
using System.Collections;
using Game.Entities.Enemy;
using Game.Entities.Logic.Components;
using Game.Systems.ObjectPooling;
using UnityEngine;

namespace Game.Entities.Logic.Deaths
{
    public class EffectDeathLogic: DeathComponent
    {
        [SerializeField] private float _timeToEffect;
        [SerializeField] private GameObject _deathEffect;
        
        public override void HandleDeath()
        {
            var effect = ObjectPoolManager.Instance.GetOrInstantiate(_deathEffect);
            effect.transform.position = transform.position;
            
            base.HandleDeath();
        }
    }
}
