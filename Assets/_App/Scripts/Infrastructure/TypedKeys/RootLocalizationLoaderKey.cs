using AncientLoot.Shared.Keys;
using DevKit.Localization;

namespace AncientLoot.Infrastructure.TypedKeys
{
    public class RootLocalizationLoaderKey : TypedKey<ILocalizationLoader>
    {
        public RootLocalizationLoaderKey(ILocalizationLoader value) : base(value)
        {
        }
    }
}