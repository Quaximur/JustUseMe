using DevKit.Localization;
using AncientLoot.Shared.Keys;

namespace AncientLoot.UI.MVVM
{
    public class SettingsLocalizationLoaderKey : TypedKey<ILocalizationLoader>
    {
        public SettingsLocalizationLoaderKey(ILocalizationLoader value) : base(value)
        {
        }
    }
}