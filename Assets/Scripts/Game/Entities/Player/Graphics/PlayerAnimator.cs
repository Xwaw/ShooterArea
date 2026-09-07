using Game.Entities.Player.Base;
using Game.Systems.WeaponSpawner;
using Game.Weapon.Base;
using UnityEngine;
using Variables.Enums.Animations;

namespace Game.Entities.Player.Graphics
{
    public class PlayerAnimator : MonoBehaviour
    {
        [SerializeField] private PlayerStateController _stateController;
        private Animator _animator;

        private float _crossFadeValue = 0f;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        private void OnEnable()
        {
            _stateController.OnStateChanged += PlayAnimation;
        }

        private void OnDisable()
        {
            _stateController.OnStateChanged -= PlayAnimation;
        }

        private void PlayAnimation(CharacterState state)
        {
            switch (state)
            {
                case CharacterState.Idle:
                    _animator.CrossFade("Idle", _crossFadeValue);
                    break;
                case CharacterState.Run:
                    _animator.CrossFade("Run", _crossFadeValue);
                    break;
                case CharacterState.Jump:
                    _animator.CrossFade("Jump", _crossFadeValue);
                    break;
                case CharacterState.Falling:
                    _animator.CrossFade("Falling", _crossFadeValue);
                    break;
                case CharacterState.Crouch:
                    _animator.CrossFade("Crouch", _crossFadeValue);
                    break;
                case CharacterState.Dodge:
                    _animator.CrossFade("Dodge", _crossFadeValue);
                    break;
                case CharacterState.Death:
                    _animator.CrossFade("Death", _crossFadeValue);
                    break;
            }
        }
    }
}