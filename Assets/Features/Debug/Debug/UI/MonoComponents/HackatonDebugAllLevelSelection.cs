using System;
using System.Collections.Generic;
using Core.Services;
using CustomPlugins.Package.Extensions;
using Cysharp.Threading.Tasks;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class HackatonDebugAllLevelSelection : MonoBehaviour
    {
        [SerializeField] private GameObject _reference;
        [SerializeField] private RectTransform _root;
        [SerializeField] private TMP_InputField _inputField;

        private HackatonLevelsConfig HackatonLevelsConfig =>
            _gameModesService.HackatonStateMachine.Resolve<HackatonLevelsConfig>();

        private HackatonStateMachine StateMachine => _gameModesService.HackatonStateMachine;

        private IHackatonLevelsService LevelsService =>
            _gameModesService.HackatonStateMachine.Resolve<IHackatonLevelsService>();

        private IHackatonLevelSpawner LevelSpawner =>
            _gameModesService.HackatonStateMachine.Resolve<IHackatonLevelSpawner>();

        [Inject] private IGameModesService _gameModesService;
        [Inject] private IPanelService _panelService;

        private List<GameObject> _levelViews;

        private void OnEnable()
        {
            _root.Clear();
            _levelViews = new List<GameObject>();
            foreach (var levelsGroup in HackatonLevelsConfig.Levels)
            {
                var obj = Instantiate(_reference, _root);
                var button = obj.GetComponent<Button>();
                button.GetComponentInChildren<TMP_Text>().text = levelsGroup.Name;
                button.onClick.AddListener(OnLevelClick);
                button.name = levelsGroup.Name;
                obj.GetComponent<RawImage>().texture = LevelPreviewService.GetTextureFor(levelsGroup);
                Debug.Log($"Initialize {obj.name}");
                _levelViews.Add(obj);
                continue;

                void OnLevelClick()
                {
                    button.onClick.RemoveListener(OnLevelClick);
                    Debug.Log($"selected {levelsGroup.Name}");
                    LevelSpawner.CleanupLevel(LevelsService.GetActiveLevelName());
                    LevelsService.SetupDebugLevel(levelsGroup.Name);
                    _panelService.HidePanelForce(PanelName.HackatonDebugPanel);
                    _panelService.HidePanelForce(PanelName.HackatonGamePanel);
                    StateMachine.EnterState<HackatonLoadLevelState>().Forget();
                }
            }

            _inputField.onValueChanged.AddListener(OnInputFieldValueChanged);
        }

        private void OnInputFieldValueChanged(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                _levelViews.ForEach(x => x.gameObject.SetActive(true));
            }
            else
            {
                foreach (var button in _levelViews)
                {
                    button.gameObject.SetActive(button.gameObject.name.Contains(text,
                        StringComparison.InvariantCultureIgnoreCase));
                }
            }
        }
    }
}