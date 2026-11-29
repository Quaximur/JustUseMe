using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DevKit.Utils;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace JustUseMe.Shared.Localization
{
    /// <summary>
    /// Loads and unloads table collections. <br/>
    /// CAUTION: Prevent tables from intersections in different instances, 
    /// because it can lead to unwanted releasing of tables. <br/>
    /// TIP: use in keyed Singletons. <br/>
    /// </summary>
    public class LocalizationLoadingService : IDisposable
    {
        private ILocaleTableCollection _tableCollection;
        private Locale _locale;
        private AsyncOperationHandle? _currentHandle;
        private bool _isLoaded = false;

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
                    _isLoaded = true;
                    return;
                }

                // Release old late loaded tables
                void OnCompleted(AsyncOperationHandle _)
                {
                    handle.Completed -= OnCompleted;

                    if (_currentHandle.HasValue &&
                        _currentHandle.Value.Equals(handle) &&
                        _currentHandle.Value.IsValid() &&
                        handle.IsValid())
                    {
                        _isLoaded = true;
                        return;
                    }

                    if (_isLoaded == true && _locale == loadingLocale)
                        return;

                    foreach (var table in _tableCollection.TableReferences)
                        LocalizationSettings.StringDatabase.ReleaseTable(table, loadingLocale);
                }

                handle.Completed += OnCompleted;

                await handle.ToUniTask(cancellationToken: token);
            }
            catch (OperationCanceledException)
            {
                FLogger.LogError<LocalizationLoadingService>($"{nameof(LoadTables)} has been cancelled");
                throw;
            }
        }


        private void ReleaseTables()
        {
            _currentHandle = null;

            if (_isLoaded)
            {
                foreach (var table in _tableCollection.TableReferences)
                    LocalizationSettings.StringDatabase.ReleaseTable(table, _locale);

                _isLoaded = false;
            }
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