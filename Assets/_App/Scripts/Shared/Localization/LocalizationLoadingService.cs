using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DevKit.Utils;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace JustUseMe.Shared.Localization
{
    /// <summary>
    /// Loads and unloads table collections.
    /// </summary>
    public class LocalizationLoadingService : IDisposable
    {
        private ILocalizationCoordinator _coordinator;
        private ILocaleTableCollection _tableCollection;

        private Locale _locale;

        public void Init(ILocalizationCoordinator coordinator, ILocaleTableCollection tableCollection)
        {
            _coordinator = coordinator;
            _tableCollection = tableCollection;
            LocalizationSettings.SelectedLocaleChanged += ReloadTables;
        }

        public async UniTask LoadTablesAsync(CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();

            _locale = LocalizationSettings.SelectedLocale;
            var loadingLocale = _locale;

            try
            {
                var count = _tableCollection.TableReferences.Count;
                var loadings = new UniTask[count];

                for (var i = 0; i < count; i++)
                    loadings[i] = _coordinator.AcquireTableAsync(_tableCollection.TableReferences[i], loadingLocale);

                await UniTask.WhenAll(loadings).AttachExternalCancellation(token);
            }
            catch (OperationCanceledException)
            {
                FLogger.LogError<LocalizationLoadingService>($"{nameof(LoadTablesAsync)} has been cancelled");
                throw;
            }
        }


        private void ReleaseTables()
        {
            foreach (var tableReference in _tableCollection.TableReferences)
                _coordinator.ReleaseTable(tableReference, _locale);
        }

        private void ReloadTables(Locale _)
        {
            ReleaseTables();
            LoadTablesAsync().Forget();
        }

        public void Dispose()
        {
            LocalizationSettings.SelectedLocaleChanged -= ReloadTables;
            ReleaseTables();
        }
    }
}