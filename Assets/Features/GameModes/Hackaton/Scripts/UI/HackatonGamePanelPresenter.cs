using System.Linq;
using Core.Sounds;
using Core.UI;
using CustomPlugins.Package.Extensions;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Package.Vibration;
using UI;
using UnityEngine;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class HackatonGamePanelPresenter : PanelPresenter<HackatonGamePanel>
    {
        [Inject] private IHackatonLevelsService _levelsService;
        [Inject] private IHackatonHintService _hintService;
        [Inject] private IPanelService _panelService;
        [Inject] private IHackatonRuntimeService _runtimeService;
        [Inject] private IHackatonGameService _gameService;
        [Inject] private IVibrationService _vibrationService;
        [Inject] private ISoundsService _soundsService;

        private FillBarHorizontal _fillBar;

        public override UniTask Initialize()
        {
            Panel.HintButton.onClick.AddListener(ShowHint);
            _fillBar = new FillBarHorizontal(Panel.FillBarImage);
            _fillBar.Initialize();

            return UniTask.CompletedTask;
        }

        public void DisableHintButton()
        {
            Panel.HintButton.gameObject.SetActive(false);
        }

        public void EnableHintButton()
        {
            Panel.HintButton.gameObject.SetActive(true);
        }

        public void UpdateFullView()
        {
            UpdatePartsCounterText();
            InitializeButtons();
            UpdateLevelNumber();
            _fillBar.SetBarSizeForce(0);
        }

        private void InitializeButtons()
        {
            Panel.HintButton.gameObject.SetActive(true);
            Panel.CompleteLevelButton.gameObject.SetActive(false);

            var hintButtonCanvasGroup = Panel.HintButton.GetComponent<CanvasGroup>();
            hintButtonCanvasGroup.alpha = 1;
            hintButtonCanvasGroup.interactable = true;

            var nextLevelButton = Panel.CompleteLevelButton.GetComponent<CanvasGroup>();
            nextLevelButton.alpha = 0;
            nextLevelButton.interactable = false;
        }

        public async UniTask PlayCompleteLevelScenario()
        {
            var token = Panel.GetCancellationTokenOnDestroy();
            var hintButtonCanvasGroup = Panel.HintButton.GetComponent<CanvasGroup>();
            hintButtonCanvasGroup.interactable = false;
            await hintButtonCanvasGroup.DOFade(0, .15f).ToUniTask(cancellationToken: token);
            Panel.HintButton.gameObject.SetActive(false);

            var nextLevelButton = Panel.CompleteLevelButton.GetComponent<CanvasGroup>();
            nextLevelButton.interactable = true;
            nextLevelButton.gameObject.SetActive(true);
            await nextLevelButton.DOFade(1, .15f).ToUniTask(cancellationToken: token);

            await Panel.CompleteLevelButton.WaitForClick(token);
        }

        private void UpdateLevelNumber() =>
            Panel.LevelNumberText.text = $"Level {_gameService.LevelNumber}";

        private void ShowHint() => 
            ShowHintAsync().Forget();

        private async UniTask ShowHintAsync()
        {
            _vibrationService.VibrateMedium();
            _soundsService.PlayAudio(SoundsGroupName.Hackaton, AudioClipName.HackatonClickPositive);
            
            _hintService.ShowHint();
        }

        public void UpdatePartsCounterText()
        {
            var correct = _runtimeService.Level.Items.Count(x => x.OnCorrectPosition());
            var all = _runtimeService.Level.Items.Count;
            Panel.PartsCounterText.text = $"{correct}/{all}";

            var clamped = MathExtensions.GetClampedValueFromZeroToOne(correct, 0, all, 0, 1);
            _fillBar.SetBarSizeFromNormalized(clamped).Forget();
        }
    }
}