using DevKit.UI.MVVM;
using DevKit.UI.MVVM.Bases;
using DevKit.Utils;
using AncientLoot.TypedKeys;
using R3;
using UnityEngine;

namespace AncientLoot.UI.MVVM
{
    public class MainMenuViewModel : ScreenViewModel
    {
        private readonly IViewBinder<SettingsViewModel> _settingsBinder;
        private readonly Subject<Unit> _startSignal;

        public MainMenuViewModel(StartSessionSubjectKey startSessionSubjectKey, 
            IViewBinder<SettingsViewModel> settingsBinder)
        {
            _startSignal = startSessionSubjectKey.Value;
            _settingsBinder = settingsBinder;
        }

        public void StartGameplay()
        {
            FLogger.Log<MainMenuViewModel>("Start Gameplay");
            _startSignal.OnNext(Unit.Default);// it can be some _campaignBinder.Open()
        }

        public void Quit()
        {
            Application.Quit();
        }

        public void OpenSettings()
        {
            _settingsBinder.Open();
        }
    }
}