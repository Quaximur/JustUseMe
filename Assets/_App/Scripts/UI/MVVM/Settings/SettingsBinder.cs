using System;
using DevKit.UI.MVVM;
using DevKit.UI.MVVM.Bases;
using JustUseMe.Data.Settings;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using JustUseMe.Shared.Localization;
using JustUseMe.Shared;
using DevKit.Utils;
using Cysharp.Threading.Tasks;
using System.Threading;
using JustUseMe.Shared.Keys;

namespace JustUseMe.UI.MVVM
{
    public class SettingsLocalizationLoaderKey : TypedKey<ILocalizationLoader>
    {
        public SettingsLocalizationLoaderKey(ILocalizationLoader value) : base(value)
        {
        }
    }

    /// <summary>
    /// Transient binder for SettingsView and SettingsViewModel. 
    /// It handles the loading of settings data and localization tables, 
    /// ensuring that the view model is properly initialized with the 
    /// necessary data once both are available. 
    /// </summary>
    public class SettingsBinder : SimpleAttachBinder<SettingsView, SettingsViewModel>
    {
        private readonly SettingsModel _settingsModel;
        private readonly ILocalizationLoader _settingsLocaleLoader;
        private readonly ILocalizationCoordinator _coordinator;

        private AsyncOperationHandle? _settingsDataHandle;
        private CancellationTokenSource _localeCts;

        public SettingsBinder(SettingsModel settingsModel,
            Func<SettingsViewModel> viewModelFactory,
            IRootUIBinder rootUIBinder,
            Func<SettingsView> viewFactory,
            SettingsLocalizationLoaderKey settingsLocaleLoaderKey,
            ILocalizationCoordinator coordinator) :
                base(viewModelFactory, rootUIBinder, viewFactory)
        {
            _settingsModel = settingsModel;
            _settingsLocaleLoader = settingsLocaleLoaderKey.Value;
            _coordinator = coordinator;
        }

        protected override SettingsViewModel GetViewModel()
        {
            var viewModel = base.GetViewModel();

            viewModel.Bind(_settingsModel);

            var settingsDataHandle = Addressables.LoadAssetAsync<SettingsDataSO>(Constants.SETTINGS_DATA_PATH);
            _settingsDataHandle = settingsDataHandle;

            var isLocaleLoaded = false;
            ISettingsData settingsData = null;

            settingsDataHandle.Completed += (handle) =>
            {
                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    if (!_settingsDataHandle.HasValue ||
                        !_settingsDataHandle.Value.Equals(handle) ||
                        handle.Status != AsyncOperationStatus.Succeeded)
                    {
                        return;
                    }

                    settingsData = handle.Result;
                    if (isLocaleLoaded)
                        viewModel.SetSettingsData(settingsData);
                }
            };

            Disposes.ResetCts(ref _localeCts);
            UniTask.Create(async () =>
            {
                _settingsLocaleLoader.Init(_coordinator);

                try
                {
                    await _settingsLocaleLoader.LoadTablesAsync(_localeCts.Token);

                    isLocaleLoaded = true;
                    if (settingsData != null)
                        viewModel.SetSettingsData(settingsData);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                finally
                {
                    Disposes.ClearCts(ref _localeCts);
                }
            }).Forget();

            return viewModel;
        }

        protected override void DisposeInstances()
        {
            _settingsDataHandle?.Release();
            _settingsDataHandle = null;

            Disposes.ClearCts(ref _localeCts);

            _settingsLocaleLoader.Dispose();

            base.DisposeInstances();
        }
    }
}