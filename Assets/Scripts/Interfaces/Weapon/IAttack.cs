using System;
using UnityEngine;

namespace Interfaces.Weapon
{
    public interface IAttack
    {
        bool LaunchProjectile(Vector2 startPos, Vector2 direction, float range, float damage);
    }
}