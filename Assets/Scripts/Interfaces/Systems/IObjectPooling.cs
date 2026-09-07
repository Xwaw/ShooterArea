using UnityEngine;
using Variables.StringEnums.Pool;

namespace Interfaces.Systems
{
    public interface IObjectPooling
    {
        void OnSpawn();
        void OnReturn();
    }
}