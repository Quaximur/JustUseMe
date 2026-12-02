using System;
using UnityEngine;

namespace JustUseMe.Shared.Localization
{
    /// <summary>
    /// Shared tables for different modules.
    /// Create a ScriptableObject LocaleTableCollectionSO for it.
    /// </summary>
    [Serializable]
    public class ConfigLocalization : BaseLocalizationLoader
    {
        [field: SerializeField] private LocaleTableCollectionSO _tableCollectionSO;

        protected override ILocaleTableCollection TableCollection => _tableCollectionSO;
    }
}