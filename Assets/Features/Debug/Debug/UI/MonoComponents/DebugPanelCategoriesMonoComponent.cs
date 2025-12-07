using System;
using System.Linq;
using UnityEngine;

namespace Features.GameDebug
{
    public class DebugPanelCategoriesMonoComponent : MonoBehaviour
    {
        [SerializeField] private ButtonSetup[] _buttonSetups;

        [Serializable]
        private struct ButtonSetup
        {
            public DebugPanelCategoryButton DebugButtonMonoBeh;
            public GameObject CategoryPanel;
        }

        private void Start()
        {
            foreach (var button in _buttonSetups)
            {
                button.DebugButtonMonoBeh.Button.onClick.AddListener(() => { OnButtonClick(button); });
            }

            OnButtonClick(_buttonSetups.First());
        }

        private void OnDestroy()
        {
            foreach (var button in _buttonSetups)
            {
                button.DebugButtonMonoBeh.Button.onClick.RemoveAllListeners();
            }
        }

        private void OnButtonClick(ButtonSetup button)
        {
            foreach (var b in _buttonSetups)
            {
                var active = b.DebugButtonMonoBeh == button.DebugButtonMonoBeh;
                b.DebugButtonMonoBeh.SetActive(active);
                b.CategoryPanel.gameObject.SetActive(active);
            }
        }
    }
}