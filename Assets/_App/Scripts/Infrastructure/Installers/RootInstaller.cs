using System;
using DevKit.Locator;
using DevKit.Saves;
using DevKit.UI.MVVM;
using R3;
using Reflex.Core;
using JustUseMe.Data.Settings;
using JustUseMe.Infrastructure.Saves;
using JustUseMe.Infrastructure.SettingsAppliers;
using JustUseMe.Infrastructure.TypedKeys;
using JustUseMe.SaveState;
using JustUseMe.Shared.Localization;
using JustUseMe.UI.MVVM;
using UnityEngine;
using Lifetime = Reflex.Enums.Lifetime;
using JustUseMe.Shared;
using Resolution = Reflex.Enums.Resolution;
using DevKit.Utils;

namespace JustUseMe.Infrastructure.Installers
{
    internal sealed class RootInstaller : MonoBehaviour, IInstaller, IDisposable
    {
        [Header("Root")]
        [SerializeField] private RootUIBinder _rootUIBinderPrefab;
        [SerializeField] private RawLocalization _rootLocalizationLoader;

        [Space(4), Header("Settings")]
        [SerializeField] private RawLocalization _settingsLocalizationLoader;
        [SerializeField] private SettingsView _settingsViewPrefab;
        [SerializeField] private ConfirmPopUpView _confirmPopUpPrefab;

        [Space(4), Header("Audio")]
        [SerializeField] private AudioPlayer _audioPlayerPrefab;

        private RootUIBinder _rootUIBinder;
        private DisposableBag _disposables = new();

        private void OnValidate()
        {
            _rootLocalizationLoader?.UpdateReferences();
            _settingsLocalizationLoader?.UpdateReferences();
        }

        public void InstallBindings(ContainerBuilder builder)
        {
            Application.quitting += OnProjectDispose;
            void OnProjectDispose()
            {
                Application.quitting -= OnProjectDispose;
                Dispose();
            }

            _rootUIBinder = Instantiate(_rootUIBinderPrefab);
            DontDestroyOnLoad(_rootUIBinder);

            builder.RegisterValue(_rootUIBinder, new Type[] { typeof(IRootUIBinder) });

            RegisterLocalization(builder);
            RegisterSaves(builder);
            RegisterUI(builder);
            RegisterAudio(builder);

            builder.RegisterValue(new RootLocalizationLoaderKey(_rootLocalizationLoader));
            _disposables.Add(_rootLocalizationLoader);

            builder.RegisterValue(new SettingsLocalizationLoaderKey(_settingsLocalizationLoader)); // used in Binder

            builder.OnContainerBuilt += OnBuilt;
        }

        private void OnBuilt(Container container)
        {
            if (container.TryGetResolver<LoadingScreen>(out var loadingScreenResolver))
            {
                var loadingScreen = (LoadingScreen)loadingScreenResolver.Resolve(container);
                loadingScreen.transform.SetParent(_rootUIBinder.transform);
            }

            InitSettings(container);
        }

        /// <summary>
        /// By default in Unity 6000.3 we have to preload all tables marked as Preload.
        /// That means that tables will be loaded with default locale even if we have 
        /// a different language selected in our game settings (from save file). 
        /// We don`t want to load redundant locale at startup.
        /// So we don`t mark any table as Preload and load them manually 
        /// with selected locale through <see cref="ILocalizationCoordinator"/>.
        /// In Unity 6.7 this problem is solved with Localization Defer Initialization.
        /// </summary>
        /// <param name="builder"></param>
        private void RegisterLocalization(ContainerBuilder builder)
        {
            var localizer = new UnityLocalizer();
            ServiceLocator.Current.Register<ILocalizer>(localizer);

            builder.RegisterType(typeof(LocalizationCoordinator), new Type[] { typeof(ILocalizationCoordinator) },
                Lifetime.Singleton, Resolution.Lazy);
        }

        private void RegisterSaves(ContainerBuilder builder)
        {
            // var serializer = new NewtonsoftSerializer();
            var serializer = new JsonUtilitySerializer();
            var storage = new FileStorage(fileExtension: "json");
            var saveSystem = new SimpleSaveSystem(serializer, storage);
            var saveStateService = new SaveStateService(saveSystem);

            saveStateService.LoadSettings();

            builder.RegisterValue(saveStateService,
                new Type[] { typeof(ISaveStateLoader), typeof(ISaveStateProvider) });

            var saveSignal = new Subject<Unit>();
            saveSignal.Subscribe(_ => saveStateService.SaveSettings())
                .AddTo(ref _disposables);

            builder.RegisterValue(new SaveSettingsSignalKey(saveSignal));

            var settingsState = saveStateService.SettingsState;
            builder.RegisterValue(settingsState, new Type[] { typeof(ISettingsState) });
            builder.RegisterType(typeof(SettingsModel), Lifetime.Singleton, Resolution.Lazy);
        }

        private void RegisterUI(ContainerBuilder builder)
        {
            builder.RegisterMVVM<SettingsView, SettingsViewModel, SettingsBinder>(_settingsViewPrefab,
                viewModelLifetime: Lifetime.Transient);

            // PopUp registration with transient binder
            builder.RegisterMVVM<ConfirmPopUpView, ConfirmPopUpViewModel>(_confirmPopUpPrefab,
                viewModelLifetime: Lifetime.Transient,
                binderLifetime: Lifetime.Transient);
        }

        private void RegisterAudio(ContainerBuilder builder)
        {
            builder.RegisterFactory<IAudioPlayer>(resolver =>
            {
                var audioPlayer = Instantiate(_audioPlayerPrefab);
                DontDestroyOnLoad(audioPlayer.gameObject);

                audioPlayer.Init();

                var settingsModel = resolver.Resolve<SettingsModel>();
                audioPlayer.AddMusicScaler(settingsModel.MusicVolume.Select(x => x / 100.0f));
                audioPlayer.AddSfxScaler(settingsModel.SfxVolume.Select(x => x / 100.0f));

                ServiceLocator.Current.Register<IAudioPlayer>(audioPlayer);

                var loadingScreen = resolver.Resolve<LoadingScreen>();
                var loadingFadeAudioScaler = new ReactiveProperty<float>();

                loadingScreen.OverlayFillProgress.Subscribe(x => loadingFadeAudioScaler.Value = 1.0f - x);
                audioPlayer.AddMusicScaler(loadingFadeAudioScaler);
                audioPlayer.AddSfxScaler(loadingFadeAudioScaler);

                loadingScreen.OnShowFinished.Subscribe(_ =>
                {
                    audioPlayer.StopAllSfx();
                    audioPlayer.PauseMusic();
                });
                loadingScreen.OnHideStarted.Subscribe(_ =>
                {
                    audioPlayer.UnPauseMusic();
                });

                return audioPlayer;
            }, Lifetime.Singleton, Resolution.Eager); // NonLazy for access from ServiceLocator
        }

        private void InitSettings(Container container)
        {
            var appSettingsModel = container.Resolve<SettingsModel>();

            var appSettingsApplier = new AppSettingsApplier();
            appSettingsApplier.BindSettings(appSettingsModel)
                .AddTo(ref _disposables);
        }

        public void Dispose()
        {
            Disposes.ClearDispose(ref _disposables);
        }
    }
}