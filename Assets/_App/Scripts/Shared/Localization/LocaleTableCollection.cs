using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace JustUseMe.Shared.Localization
{
    [Serializable]
    public class LocaleTableCollection : ILocaleTableCollection
    {
        public IReadOnlyList<TableReference> TableReferences => _tableReferences;
        
        [SerializeField, ValidateTable]
        private TableReference[] _tableReferences;
    }
}