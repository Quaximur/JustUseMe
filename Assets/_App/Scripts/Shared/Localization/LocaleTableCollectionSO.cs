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

        [SerializeField, ValidateTable]
        private TableReference[] _tableReferences;
    }
}