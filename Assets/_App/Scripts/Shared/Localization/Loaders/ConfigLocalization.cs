using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace JustUseMe.Shared.Localization
{
    /// <summary>
    /// Shared tables for different modules.
    /// Create a ScriptableObject LocaleTableCollectionSO for it.
    /// </summary>
    [Serializable]
    public class ConfigLocalization : BaseLocalizationLoader
    {
        [SerializeField] private LocaleTableCollectionSO _tableCollectionSO;

        protected override IReadOnlyList<TableReference> TableReferences => _tableCollectionSO.TableReferences;
    }
}