using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace JustUseMe.Shared.Localization
{
    [Serializable]
    public abstract class BaseLocalizationLoader : ILocalizationLoader
    {
        protected LocalizationLoadingService _localizationLoadingService;

        protected abstract ILocaleTableCollection TableCollection { get; }
        
        public virtual void Init(ILocalizationCoordinator coordinator)
        {
            _localizationLoadingService = new LocalizationLoadingService();
            _localizationLoadingService.Init(coordinator, TableCollection.TableReferences);
        }

        public virtual UniTask LoadTablesAsync(CancellationToken token = default)
        {
            return _localizationLoadingService.LoadTablesAsync(token);
        }

        public virtual void Dispose()
        {
            _localizationLoadingService?.Dispose();
        }
    }
}