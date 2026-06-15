using System;
using System.Collections;
using Game.Systems.WeaponSpawner;
using Game.Weapon.Base;
using UnityEditor;
using UnityEngine;

namespace Game.Weapon.Graphics
{
    public class WeaponMuzzleFlashRender : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private float _lifeTime;
        [SerializeField] private WeaponLogicBase _currentLogic;

        private float _currentTime;

        private void Awake()
        {
            _spriteRenderer.enabled = false;
            _currentLogic.WeaponShot += AddMuzzleFlash;
        }

        private void OnDestroy()
        {
            _currentLogic.WeaponShot -= AddMuzzleFlash;
        }

        private void Update()
        {
            if (!_spriteRenderer.enabled) return;
            
            _currentTime += Time.deltaTime;
            
            if (!(_currentTime >= _lifeTime)) return;
            _spriteRenderer.enabled = false;
            _currentTime = 0;
        }

        private void AddMuzzleFlash()
        {
            _spriteRenderer.enabled = false;
            _currentTime = 0;
            
            _spriteRenderer.enabled = true;
        }
    }
}