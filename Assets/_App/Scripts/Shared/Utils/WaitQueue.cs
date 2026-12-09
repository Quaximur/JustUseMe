using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace AncientLoot.Shared.Utils
{
    public class WaitQueue
    {
        private readonly List<Func<CancellationToken, UniTask>> _awaitableFuncs = new();

        public async UniTask ExecuteAsync(CancellationToken token = default)
        {
            if (_awaitableFuncs.Count == 0)
                return;
                
            foreach (var awaitableFunc in _awaitableFuncs)
                await awaitableFunc(token);
        }

        /// <summary> 
        /// Add to wait group. Func will start executing in queue after <see cref="ExecuteAsync"/> call
        /// </summary>
        public void Enqueue(Func<CancellationToken, UniTask> awaitableFunc)
        {
            _awaitableFuncs.Add(awaitableFunc);
        }
    }
}