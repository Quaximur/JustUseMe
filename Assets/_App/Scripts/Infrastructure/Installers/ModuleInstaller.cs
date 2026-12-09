using System;
using Cysharp.Threading.Tasks;
using DevKit.Utils;
using R3;
using Reflex.Core;
using AncientLoot.Infrastructure.TypedKeys;
using UnityEngine;
using System.Threading;

namespace AncientLoot.Infrastructure.Installers
{
    public abstract class ModuleInstaller : MonoBehaviour, IInstaller, IModuleInstaller, IDisposable
    {
        public abstract void Install(ContainerBuilder builder);
        public abstract UniTask OnInitialize(CancellationToken token = default);

        protected Container Container { get; private set; }
        protected DisposableBag _disposables = new();

        void IInstaller.InstallBindings(ContainerBuilder builder)
        {
            Install(builder);
            builder.OnContainerBuilt += OnBuilt;
        }

        private void OnBuilt(Container container)
        {
            Container = container;

            var waitQueue = container.Resolve<BootstrapWaitQueueKey>().Value;
            waitQueue.Enqueue(OnInitialize);
        }

        private void OnDestroy()
        {
            Dispose();
        }

        public virtual void Dispose()
        {
            Disposes.ClearDispose(ref _disposables);
        }
    }
}