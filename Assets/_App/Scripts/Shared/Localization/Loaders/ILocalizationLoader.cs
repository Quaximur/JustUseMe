using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace JustUseMe.Shared.Localization
{
    public interface ILocalizationLoader : IDisposable
    {
        public void Init(ILocalizationCoordinator coordinator);
        public UniTask LoadTablesAsync(CancellationToken token = default);
    }
}