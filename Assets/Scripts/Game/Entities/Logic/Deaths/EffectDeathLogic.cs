using System;
using System.Collections;
using Game.Entities.Enemy;
using Game.Entities.Logic.Components;
using UnityEngine;

namespace Game.Entities.Logic.Deaths
{
    public class EffectDeathLogic: DeathComponent
    {
        [SerializeField] private float _timeToEffect;
        [SerializeField] private GameObject _deathEffect;
        private GameObject _deathEffectInstance;

        private void Awake()
        {
            _deathEffectInstance = Instantiate(_deathEffect);
            
            _deathEffectInstance.SetActive(false);
        }

        public override void HandleDeath()
        {
            _deathEffectInstance.transform.position = transform.position;
            _deathEffectInstance.SetActive(true);
            
            Destroy(gameObject);
        }
    }
}
