// https://github.com/workavast/Blame-Game 2025 Rodion

using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace JustUseMe.Shared.Localization
{
    [Serializable]
    public class SerializableLocalizationLoader : ILocalizationLoader
    {
        [field: SerializeField] private LocaleTableCollectionSO _tableCollectionSO;

        private LocalizationLoadingService _localizationLoadingService;
        
        public void Init(ILocalizationCoordinator coordinator)
        {
            _localizationLoadingService = new LocalizationLoadingService();
            _localizationLoadingService.Init(coordinator, _tableCollectionSO.TableReferences);
        }

        public UniTask LoadTablesAsync(CancellationToken token = default)
        {
            return _localizationLoadingService.LoadTablesAsync(token);
        }

        public void Dispose()
        {
            _localizationLoadingService?.Dispose();
        }
    }
}