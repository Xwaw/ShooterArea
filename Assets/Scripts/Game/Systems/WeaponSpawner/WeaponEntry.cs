using Game.Weapon.Base;
using Interfaces.Weapon;
using UnityEngine;

namespace Game.Systems.WeaponSpawner
{
    public class WeaponEntry
    {
        public GameObject Prefab;
        public GameObject Instance;
        public WeaponLogicBase WeaponLogic;
        public bool IsEquipped;

        public void Show()
        {
            Instance.SetActive(true);
            IsEquipped = true;
        }

        public void Hide()
        {
            Instance.SetActive(false);
            IsEquipped = false;
        }
    }
}