using System;
using UnityEngine;

namespace JustUseMe.Shared.Localization
{
    /// <summary>
    /// Individual copies of tables.
    /// Call UpdateReferences() in OnValidate().
    /// </summary>
    [Serializable]
    public class RawLocalization : BaseLocalizationLoader
    {
        [field: SerializeField] private LocaleTableCollection _tableCollection;

        protected override ILocaleTableCollection TableCollection => _tableCollection;

        public void UpdateReferences()
        {
            _tableCollection?.UpdateReferences();
        }
    }
}