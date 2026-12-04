using Cysharp.Threading.Tasks;
using R3;
using Reflex.Core;
using JustUseMe.Shared.Localization;
using UnityEngine;
using System.Threading;
using Lifetime = Reflex.Enums.Lifetime;
using Resolution = Reflex.Enums.Resolution;
using DevKit.InterfaceSerialization;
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
        [SerializeField] private LocaleTableCollectionSO[] _commonTables;
        [SerializeField] private LocaleTableCollection _specificTables;

        private LocalizationLoadingService _localizationLoadingService;

        private void OnValidate()
        {
            if (_specificTables == null)
                return;
                
            if (!_specificTables.CheckReferences())
                FLogger.LogWarning<LocalizationInstaller>($"Invalid table references in the '{name}'.");
        }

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

            if (_commonTables != null)
            {
                foreach (var collection in _commonTables)
                {
                    if (collection == null || collection.TableReferences == null)
                        continue;

                    foreach (var table in collection.TableReferences)
                    {
                        if (!table.Equals(default))
                            result.Add(table);
                        else
                            FLogger.LogWarning($"Null table in {nameof(LocaleTableCollectionSO)}: {collection.name}");
                    }
                }
            }

            if (_specificTables?.TableReferences != null)
            {
                foreach (var table in _specificTables.TableReferences)
                {
                    if (!table.Equals(default))
                        result.Add(table);
                    else
                        FLogger.LogWarning($"Null table in {nameof(LocaleTableCollection)}: {name}");
                }
            }

            return result.Count > 0
                ? result.ToArray()
                : null;
        }
    }
}