using Cysharp.Threading.Tasks;
using DevKit.Utils;
using Reflex.Core;
using Reflex.Injectors;
using JustUseMe.Infrastructure.TypedKeys;
using UnityEngine;
using UnityEngine.Localization.Settings;
using JustUseMe.Shared.Localization;

namespace JustUseMe.Infrastructure
{
    internal sealed class EntryPoint
    {
        private static EntryPoint _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Enter()
        {
            _instance = new();
            _instance.Run();
        }

        private void Run()
        {
            var loadingScreenPrefab = Resources.Load<LoadingScreen>("loading_screen");
            var loadingScreen = Object.Instantiate(loadingScreenPrefab);
            Object.DontDestroyOnLoad(loadingScreen);

            loadingScreen.Show();

            ContainerScope.OnRootContainerBuilding += builder =>
            {
                builder.RegisterValue(loadingScreen);
                FLogger.Log<EntryPoint>("Additional Root registrations");
            };

            RunAsync().Forget();

            return;

            async UniTaskVoid RunAsync()
            {
                await LocalizationSettings.InitializationOperation;

                UnityInjector.InitRootContainer();

                var localizationLoader = Container.RootContainer.Resolve<RootLocalizationLoaderKey>().Value;
                var coordinator = Container.RootContainer.Resolve<ILocalizationCoordinator>();
                localizationLoader.Init(coordinator);

                await localizationLoader.LoadTablesAsync();

                var sceneLoader = new SceneLoader(loadingScreen);

                await sceneLoader.LoadStartScene();
            }
        }
    }
}