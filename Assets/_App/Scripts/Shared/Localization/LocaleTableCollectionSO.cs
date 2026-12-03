using System.Collections.Generic;
using DevKit.Utils;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace JustUseMe.Shared.Localization
{
    [CreateAssetMenu(fileName = nameof(LocaleTableCollectionSO),
        menuName = "Scriptable Objects/" + nameof(LocaleTableCollectionSO))]
    public class LocaleTableCollectionSO : ScriptableObject, ILocaleTableCollection
    {
        public IReadOnlyList<TableReference> TableReferences => _tableReferences;

        [SerializeField, InspectorReadOnly]
        private InspectorReadonlyList<TableReference> _tableReferences;

#if UNITY_EDITOR
        [SerializeField] private UnityEditor.Localization.StringTableCollection[] _tables;

        private void OnValidate()
        {
            UpdateReferences();
        }

        private void OnEnable()
        {
            UpdateReferences();
        }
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
                else
                    FLogger.LogWarning($"Null table in {nameof(LocaleTableCollectionSO)}: {name}");
            }
#endif
        }
    }
}