using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace JustUseMe.Shared.Localization
{
    [CreateAssetMenu(fileName = nameof(LocaleTableCollectionSO),
        menuName = "Scriptable Objects/" + nameof(LocaleTableCollectionSO))]
    public class LocaleTableCollectionSO : ScriptableObject, ILocaleTableCollection
    {
        public IReadOnlyList<TableReference> TableReferences => _rawData.TableReferences;

        [SerializeField]
        private LocaleTableCollection _rawData;

#if UNITY_EDITOR
        private void OnValidate()
            => _rawData?.UpdateReferences();

        private void OnEnable()
            => _rawData?.UpdateReferences();
#endif
    }
}