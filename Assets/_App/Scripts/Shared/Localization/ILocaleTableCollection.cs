using System.Collections.Generic;
using UnityEngine.Localization.Tables;

namespace JustUseMe.Shared.Localization
{
    public interface ILocaleTableCollection
    {
        IReadOnlyList<TableReference> TableReferences { get; }
    }
}