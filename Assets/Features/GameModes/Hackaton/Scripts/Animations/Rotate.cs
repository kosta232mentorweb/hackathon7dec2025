using UnityEngine;

namespace Other
{
    public class Rotate : MonoBehaviour
    {
        [SerializeField] private Vector3 _speed;
        
        private void LateUpdate()
        {
            transform.eulerAngles += _speed;
        }
    }
}