using UnityEngine;

namespace Game.Combat.Graphics
{
    public class ArmsPivotAttacher : MonoBehaviour
    {
        [SerializeField] private Transform _armsPivot;

        private void Update()
        {
            if (_armsPivot == null) return;
            transform.position = _armsPivot.position;
        }
    }
}
