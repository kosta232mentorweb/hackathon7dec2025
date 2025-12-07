using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public class HackatonDragObjectMechanism
    {
        private const float DragSpeed = 50;

        private Vector3 _offset;
        private GameObject _gameObject;

        private readonly Camera _mainCamera;
        private HackatonDragBordersZone _bordersZone;

        private float _activeZPosition;

        public HackatonDragObjectMechanism(Camera mainCamera)
        {
            _mainCamera = mainCamera;
            _activeZPosition = -10f;
        }

        public void Setup(GameObject gameObject)
        {
            _gameObject = gameObject;
            _bordersZone = gameObject.GetComponent<HackatonDragBordersZone>();

            _activeZPosition -= 0.1f;

            Vector3 mousePosition = _mainCamera.ScreenToWorldPoint(Input.mousePosition);
            _offset = _gameObject.transform.position - mousePosition;
            _offset.z = 0;
        }

        public void Update()
        {
            Vector3 mousePosition = _mainCamera.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = _activeZPosition;
            var targetPos = mousePosition + _offset;
            if (_bordersZone != null)
            {
                var simplified = new Vector2(targetPos.x, targetPos.y);
                if (_bordersZone.Zone.bounds.Contains(simplified) == false)
                    return;
            }

            _gameObject.transform.position =
                Vector3.Lerp(_gameObject.transform.position, targetPos, DragSpeed * Time.deltaTime);
        }

        public void Cleanup()
        {
            if (_activeZPosition <= -38f)
            {
                _activeZPosition = -10f;
            }

            _bordersZone = null;
            _gameObject = null;
        }
    }
}