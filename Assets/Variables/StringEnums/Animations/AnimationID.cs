using UnityEngine;

namespace Variables.StringEnums.Animations
{
    public static class AnimationID
    {
        public static readonly int Idle = Animator.StringToHash("Idle");
        public static readonly int Run = Animator.StringToHash("Run");
        public static readonly int Jump = Animator.StringToHash("Jump");
        public static readonly int Falling = Animator.StringToHash("Falling");
        public static readonly int Crouch = Animator.StringToHash("Crouch");
        public static readonly int Dodge = Animator.StringToHash("Dodge");
        //public static readonly int Kick = Animator.StringToHash("Kick");
    }
}