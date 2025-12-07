using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public class HintButtonView : MonoBehaviour
    {
        [SerializeField] private GameObject _normal;
        [SerializeField] private GameObject _loading;

        private void Start()
        {
            SetNormal();
        }

        public void SetNormal()
        {
            _normal.gameObject.SetActive(true);
            _loading.gameObject.SetActive(false);
        }

        public void SetLoading()
        {
            _loading.gameObject.SetActive(true);
            _normal.gameObject.SetActive(false);
        }
    }
}