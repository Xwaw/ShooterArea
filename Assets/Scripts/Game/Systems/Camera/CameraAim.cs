using Game.Entities.Player.Input;
using Unity.Cinemachine;
using UnityEngine;

namespace Game.Systems.Camera
{
    public class CameraAim : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera _cinemachineCamera;
        [SerializeField] private float _maxMouseAim = 4f;
        [SerializeField] private InputController _inputController;

        private CinemachinePositionComposer _composer;
        private UnityEngine.Camera _camera;
        
        public bool IsAiming { get; set; }

        private void Awake()
        {
            _composer = _cinemachineCamera.GetComponent<CinemachinePositionComposer>();
            _camera = UnityEngine.Camera.main;
        }

        private void LateUpdate()
        {
            if (!IsAiming)
            {
                _composer.TargetOffset = Vector3.zero;
                return;
            }
            
            SetCameraAiming();
        }

        private void SetCameraAiming()
        {
            var viewport = _camera.ScreenToViewportPoint(_inputController.MousePosition);

            var centered = new Vector2(
                viewport.x - 0.5f,
                viewport.y - 0.5f
            );

            var mouseOffset = new Vector3(
                centered.x,
                centered.y,
                0
            ) * (_maxMouseAim * 2f);

            _composer.TargetOffset = mouseOffset;
        }
    }
}
