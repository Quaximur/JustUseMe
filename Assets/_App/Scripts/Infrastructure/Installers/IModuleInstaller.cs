using System.Threading;
using Cysharp.Threading.Tasks;
using Reflex.Core;

namespace AncientLoot.Infrastructure.Installers
{
    public interface IModuleInstaller
    {
        public void Install(ContainerBuilder containerBuilder);
        public UniTask OnInitialize(CancellationToken token = default);
    }
}