using System;
using DevKit.UI.MVVM;
using DevKit.UI.MVVM.Bases;
using JustUseMe.Data.Settings;
using R3;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using JustUseMe.Shared;

namespace JustUseMe.UI.MVVM
{
    /// <summary>
    /// Transient binder for SettingsView and SettingsViewModel. 
    /// It handles the loading of settings data and localization tables, 
    /// ensuring that the view model is properly initialized with the 
    /// necessary data once both are available. 
    /// </summary>
    public class SettingsBinder : SimpleAttachBinder<SettingsView, SettingsViewModel>
    {
        private readonly SettingsModel _settingsModel;
        private AsyncOperationHandle? _settingsDataHandle;

        public SettingsBinder(SettingsModel settingsModel,
            Func<SettingsViewModel> viewModelFactory,
            IRootUIBinder rootUIBinder,
            Func<SettingsView> viewFactory) :
                base(viewModelFactory, rootUIBinder, viewFactory)
        {
            _settingsModel = settingsModel;
        }

        protected override SettingsViewModel GetViewModel()
        {
            var viewModel = base.GetViewModel();

            viewModel.Bind(_settingsModel);

            var settingsDataHandle = Addressables.LoadAssetAsync<SettingsDataSO>(Constants.SETTINGS_DATA_PATH);
            _settingsDataHandle = settingsDataHandle;

            settingsDataHandle.Completed += OnCompleted;

            return viewModel;

            void OnCompleted(AsyncOperationHandle<SettingsDataSO> handle)
            {
                if (!_settingsDataHandle.HasValue ||
                    !_settingsDataHandle.Value.Equals(handle) ||
                    handle.Status != AsyncOperationStatus.Succeeded)
                {
                    return;
                }

                var settingsData = handle.Result;
                if (settingsData != null)
                    viewModel.SetSettingsData(settingsData);
            }
        }

        protected override void DisposeInstances()
        {
            _settingsDataHandle?.Release();
            _settingsDataHandle = null;

            base.DisposeInstances();
        }
    }
}