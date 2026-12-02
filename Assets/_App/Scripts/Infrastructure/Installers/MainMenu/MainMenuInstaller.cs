using Cysharp.Threading.Tasks;
using DevKit.UI.MVVM;
using Reflex.Core;
using JustUseMe.UI.MVVM;
using UnityEngine;
using System.Threading;
using JustUseMe.Shared.Localization;
using R3;

namespace JustUseMe.Infrastructure.Installers
{
    public class MainMenuInstaller : ModuleInstaller
    {
        [SerializeField] private MainMenuView _mainMenuViewPrefab;
        [SerializeField] private RawLocalization _mainMenuLocalizationLoader;

        public override void Install(ContainerBuilder builder)
        {
            builder.RegisterMVVM<MainMenuView, MainMenuViewModel>(_mainMenuViewPrefab);
        }

        public override async UniTask OnInitialize(CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            
            var coordinator = Container.Resolve<ILocalizationCoordinator>();
            _mainMenuLocalizationLoader.Init(coordinator);
            _mainMenuLocalizationLoader.AddTo(ref _disposables);
            
            await _mainMenuLocalizationLoader.LoadTablesAsync(token);

            var mainMenuBinder = Container.Resolve<IViewBinder<MainMenuViewModel>>();
            mainMenuBinder.Open();
        }

        private void OnValidate()
        {
            _mainMenuLocalizationLoader?.UpdateReferences();
        }
    }
}