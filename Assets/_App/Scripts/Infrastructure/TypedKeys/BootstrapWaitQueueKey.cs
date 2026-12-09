using JustUseMe.Shared.Keys;
using JustUseMe.Shared.Utils;

namespace JustUseMe.Infrastructure.TypedKeys
{
    public class BootstrapWaitQueueKey : TypedKey<WaitQueue>
    {
        public BootstrapWaitQueueKey(WaitQueue value) : base(value)
        {
        }
    }
}