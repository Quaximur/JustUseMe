using JustUseMe.Shared.Localization;
using JustUseMe.Shared.Keys;

namespace JustUseMe.UI.MVVM
{
    public class SettingsLocalizationLoaderKey : TypedKey<ILocalizationLoader>
    {
        public SettingsLocalizationLoaderKey(ILocalizationLoader value) : base(value)
        {
        }
    }
}