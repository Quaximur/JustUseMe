using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace JustUseMe.Shared.Localization
{
    /// <summary>
    /// Individual copies of tables.
    /// Call UpdateReferences() in OnValidate().
    /// </summary>
    [Serializable]
    public class RawLocalization : BaseLocalizationLoader
    {
        [SerializeField, ValidateTable]
        private TableReference[] _tableReferences;
        
        protected override IReadOnlyList<TableReference> TableReferences => _tableReferences;
    }
}