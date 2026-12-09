using Cysharp.Threading.Tasks;
using DevKit.UI.MVVM;
using Reflex.Core;
using AncientLoot.UI.MVVM;
using UnityEngine;
using System.Threading;
using DevKit.Localization;
using R3;

namespace AncientLoot.Infrastructure.Installers
{
    public class MainMenuInstaller : ModuleInstaller
    {
        [SerializeField] private MainMenuView _mainMenuViewPrefab;
        [SerializeField] private ConfigLocalization _mainMenuLocalization;

        public override void Install(ContainerBuilder builder)
        {
            builder.RegisterMVVM<MainMenuView, MainMenuViewModel>(_mainMenuViewPrefab);
        }

        public override async UniTask OnInitialize(CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();

            var coordinator = Container.Resolve<ILocalizationCoordinator>();
            _mainMenuLocalization.Init(coordinator);
            _mainMenuLocalization.AddTo(ref _disposables);

            await _mainMenuLocalization.LoadTablesAsync(token);

            var mainMenuBinder = Container.Resolve<IViewBinder<MainMenuViewModel>>();
            mainMenuBinder.Open();
        }
    }
}