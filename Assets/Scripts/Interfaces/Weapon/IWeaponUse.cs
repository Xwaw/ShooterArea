using UnityEngine;
using Vector3 = UnityEngine.Vector3;

namespace Interfaces.Weapon
{
    public interface IWeaponUse
    { 
        bool StartAttack();
        bool UpdateAttack();
        bool EndAttack();

        void TryReload();
    }
}