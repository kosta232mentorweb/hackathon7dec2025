using Core.UI;
using Cysharp.Threading.Tasks;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Features.GameLoadingScreen
{
    public class GameLoadingPanel : PanelBase
    {
        public TMP_Text DescriptionText { get; private set; }
        public FillBarHorizontal FillBar { get; private set; }
        
        [field: SerializeField] public RectTransform LoadingTextRoot { get; private set; }
        [field: SerializeField] public Button SupportButton { get; private set; }

        [SerializeField] private Image _fillBarImage;
        [SerializeField] private GameObject _loadingTextImage;

        public void Initialize()
        {
            FillBar = new FillBarHorizontal(_fillBarImage);
            FillBar.Initialize();
            FillBar.SetBarSizeFromNormalized(1, 5f).Forget();
        }

        public void InitializeText(TMP_Text text)
        {
            _loadingTextImage.gameObject.SetActive(false);
            DescriptionText = text;
        }
    }
}