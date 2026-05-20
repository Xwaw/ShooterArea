using System;
using UnityEngine;
using Variables.StringEnums.Attack;

namespace Interfaces.Weapon
{
    public interface IAttack
    {
        bool ActiveAttack(AttackContext context);
    }
}