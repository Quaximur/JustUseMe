using JustUseMe.Shared.Keys;
using DevKit.Localization;

namespace JustUseMe.Infrastructure.TypedKeys
{
    public class RootLocalizationLoaderKey : TypedKey<ILocalizationLoader>
    {
        public RootLocalizationLoaderKey(ILocalizationLoader value) : base(value)
        {
        }
    }
}