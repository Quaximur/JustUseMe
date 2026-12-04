using Cysharp.Threading.Tasks;
using R3;
using Reflex.Core;
using JustUseMe.Shared.Localization;
using UnityEngine;
using System.Threading;
using Lifetime = Reflex.Enums.Lifetime;
using Resolution = Reflex.Enums.Resolution;
using System.Linq;
using System.Collections.Generic;
using UnityEngine.Localization.Tables;
using DevKit.Utils;

namespace JustUseMe.Infrastructure.Installers
{
    /// <summary>
    /// Simple Installer for a bunch of scene scoped tables.
    /// CAUTION: Should be only one in a scope.
    /// </summary>
    public class LocalizationInstaller : ModuleInstaller
    {
        [SerializeField] private LocaleTableCollectionSO[] _tablesConfigs;

        private LocalizationLoadingService _localizationLoadingService;

        public override void Install(ContainerBuilder builder)
        {
        }

        public override async UniTask OnInitialize(CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();

            var tables = GetCollectedTablesOrNull();
            if (tables == null)
                return;

            var coordinator = Container.Resolve<ILocalizationCoordinator>();

            _localizationLoadingService = new LocalizationLoadingService();
            _localizationLoadingService.Init(coordinator, tables);
            _localizationLoadingService.AddTo(ref _disposables);

            await _localizationLoadingService.LoadTablesAsync(token);
        }

        private IReadOnlyList<TableReference> GetCollectedTablesOrNull()
        {
            var result = new HashSet<TableReference>();

            if (_tablesConfigs == null || _tablesConfigs.Length == 0)
                return null;

            foreach (var tables in _tablesConfigs)
            {
                if (tables == null)
                {
                    FLogger.LogWarning($"Null table config in {nameof(LocaleTableCollection)}");
                    continue;
                }

                if (tables.TableReferences == null || tables.TableReferences.Count == 0)
                    continue;

                if (string.IsNullOrEmpty(tables.name))
                    FLogger.LogWarning($"Empty name for {nameof(LocaleTableCollection)}");

                foreach (var tableReference in tables.TableReferences)
                {
                    if (!tableReference.Equals(default))
                        result.Add(tableReference);
                    else
                        FLogger.LogWarning($"Empty table in {nameof(LocaleTableCollection)}: {name}");
                }
            }

            return result.Count > 0
                ? result.ToArray()
                : null;
        }
    }
}