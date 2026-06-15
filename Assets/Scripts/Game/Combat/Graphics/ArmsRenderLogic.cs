using Game.Combat.Base;
using Game.Entities.Logic.Graphics;
using Game.Entities.Player.Input;
using UnityEngine;

namespace Game.Combat.Graphics
{
    public class ArmsRenderLogic : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _renderPlayer;
        [SerializeField] private CombatLogic _combatLogic;
        [SerializeField] private RenderLogic _renderLogic;

        private void Update()
        {
            if (_combatLogic.IsAttacking)
            {
                _renderPlayer.flipX = true;
            };
            _renderPlayer.flipX = _renderLogic.FacingDirection < 0;
        }
    }
}