using System;
using System.Collections.Generic;
using DevKit.Utils;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace JustUseMe.Shared.Localization
{
    [Serializable]
    public class LocaleTableCollection : ILocaleTableCollection
    {
        public IReadOnlyList<TableReference> TableReferences => _tableReferences;

        [SerializeField, InspectorReadOnly]
        private InspectorReadonlyList<TableReference> _tableReferences;
        
        [SerializeField, ValidateTable]
        private List<TableReference> _testTableReferences;
        
#if UNITY_EDITOR
        [SerializeField] private UnityEditor.Localization.StringTableCollection[] _tables;
#endif

        public void UpdateReferences()
        {
#if UNITY_EDITOR
            if (_tables == null)
                return;

            _tableReferences.Clear();
            _tableReferences.Capacity = _tables.Length;

            foreach (var table in _tables)
            {
                if (table != null)
                    _tableReferences.Add(table.TableCollectionName);
            }
#endif
        }
    }
}