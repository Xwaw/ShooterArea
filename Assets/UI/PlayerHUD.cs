using System.Collections.Generic;
using Game.Entities.Base;
using Game.Systems.Inventory;
using Game.Systems.WeaponSpawner;
using Game.Weapon.Base;
using Interfaces.Entity;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
    public class PlayerHUD : MonoBehaviour
    {
        private VisualElement _document;
        private readonly string[] _containerNames = {"HealthValue", "HealthBar", "WeaponName", "AmmoValue"};
        
        // Health Container
        private Label _healthLabel;
        private VisualElement _healthBar;
        
        // Weapon Container //
        private Label _weaponName;
        private Label _ammoValue;
        
        [SerializeField] private WeaponController _weaponEntry;
        [SerializeField] private HealthController _healthController;
        
        private void Awake()
        {
            _document = GetComponent<UIDocument>().rootVisualElement;

            _healthLabel = _document.Query<Label>(_containerNames[0]);
            _healthBar = _document.Query<VisualElement>(_containerNames[1]);

            _weaponName = _document.Query<Label>(_containerNames[2]);
            _ammoValue = _document.Query<Label>(_containerNames[3]);
        }
        
        private void Update()
        {
            if(_weaponEntry == null || _weaponEntry.ActiveWeapon == null) return;
            if(_healthController == null) return;
            
            _ammoValue.text = _weaponEntry.ActiveWeapon.WeaponLogic.CurrentAmmo + " / " +
                              _weaponEntry.ActiveWeapon.WeaponLogic.MagazineCurrentAmmo;

            _healthLabel.text = _healthController.Health + "%";
            _healthBar.style.width = Length.Percent((_healthController.Health / 130f) * 100);
        }
    }
}
