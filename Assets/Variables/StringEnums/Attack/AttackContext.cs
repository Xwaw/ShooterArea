using UnityEngine;

namespace Variables.StringEnums.Attack
{
    public class AttackContext
    {
        public Vector2 StartPosition;
        public Vector2 Direction;

        public float Range;
        public float Damage;
        
        public Transform HitMarker;
        public Vector2 MousePosition;
    }
}