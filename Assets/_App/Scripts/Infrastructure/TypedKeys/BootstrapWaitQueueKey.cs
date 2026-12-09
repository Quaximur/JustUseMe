using AncientLoot.Shared.Keys;
using AncientLoot.Shared.Utils;

namespace AncientLoot.Infrastructure.TypedKeys
{
    public class BootstrapWaitQueueKey : TypedKey<WaitQueue>
    {
        public BootstrapWaitQueueKey(WaitQueue value) : base(value)
        {
        }
    }
}