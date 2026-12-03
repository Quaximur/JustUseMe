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
        [SerializeField] private InterfaceReference<ILocaleTableCollection> _commonTables;
        [SerializeField] private LocaleTableCollection _specificTables;

        private LocalizationLoadingService _localizationLoadingService;

        private void OnValidate()
        {
            if (_specificTables == null || !_specificTables.CheckReferences())
                FLogger.LogWarning<LocalizationInstaller>($"Invalid table references in the '{name}'.");
        }

        public override void Install(ContainerBuilder builder)
        {
        }

        public override async UniTask OnInitialize(CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();

            var tables = CollectTables();
            if (tables == null)
                return;

            var coordinator = Container.Resolve<ILocalizationCoordinator>();

            _localizationLoadingService = new LocalizationLoadingService();
            _localizationLoadingService.Init(coordinator, tables);
            _localizationLoadingService.AddTo(ref _disposables);

            await _localizationLoadingService.LoadTablesAsync(token);
        }

        private IReadOnlyList<TableReference> CollectTables()
        {
            var common = _commonTables?.Value?.TableReferences;
            var specific = _specificTables?.TableReferences;

            var hasCommon = common is { Count: > 0 };
            var hasSpecific = specific is { Count: > 0 };

            if (hasCommon && hasSpecific)
                return common.Concat(specific).ToArray();

            if (hasCommon)
                return common;
                
            if (hasSpecific)
                return specific;

            return null;
        }
    }
}