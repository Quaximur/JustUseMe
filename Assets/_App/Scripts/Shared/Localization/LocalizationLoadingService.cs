using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace JustUseMe.Shared.Localization
{
    public class LocalizationLoadingService : IDisposable
    {
        private ILocaleTableCollection _tableCollection;
        private Locale _locale;
        private AsyncOperationHandle? _currentHandle;

        public void Init(ILocaleTableCollection tableCollection)
        {
            _tableCollection = tableCollection;
            LocalizationSettings.SelectedLocaleChanged += ReloadTables;
        }

        public async UniTask LoadTables(CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();

            if (_currentHandle.HasValue)
                return;

            _locale = LocalizationSettings.SelectedLocale;
            var loadingLocale = _locale;

            try
            {
                var handle = LocalizationSettings.StringDatabase.PreloadTables(_tableCollection.TableReferences,
                    _locale);

                _currentHandle = handle;

                if (handle.IsDone)
                {
                    Addressables.ResourceManager.Acquire(handle);
                    foreach (var table in _tableCollection.TableReferences)
                        LocalizationSettings.StringDatabase.ReleaseTable(table, loadingLocale);

                    return;
                }

                void OnCompleted(AsyncOperationHandle x)
                {
                    if (x.IsValid())
                    {
                        Addressables.ResourceManager.Acquire(handle);
                        foreach (var table in _tableCollection.TableReferences)
                            LocalizationSettings.StringDatabase.ReleaseTable(table, loadingLocale);

                    }
                    else if (loadingLocale != _locale)
                    {
                        foreach (var table in _tableCollection.TableReferences)
                            LocalizationSettings.StringDatabase.ReleaseTable(table, loadingLocale);
                    }

                    handle.Completed -= OnCompleted;
                }
                
                handle.Completed += OnCompleted;

                await handle.ToUniTask(cancellationToken: token);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
        }

        private void ReleaseTables()
        {
            if (_currentHandle.HasValue && _currentHandle.Value.IsValid())
                _currentHandle.Value.Release();

            _currentHandle = null;

            foreach (var table in _tableCollection.TableReferences)
                LocalizationSettings.StringDatabase.ReleaseTable(table, _locale);
        }

        private void ReloadTables(Locale _)
        {
            ReleaseTables();
            LoadTables().Forget();
        }

        public void Dispose()
        {
            LocalizationSettings.SelectedLocaleChanged -= ReloadTables;
            ReleaseTables();
        }
    }
}