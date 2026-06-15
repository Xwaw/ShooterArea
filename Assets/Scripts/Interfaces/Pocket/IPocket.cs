using Game.Entities.Base;
using Interfaces.Entity;
using UnityEngine;

namespace Interfaces.Pocket
{
    public interface IPocket
    {
        bool Use(GameObject target);
    }
}