#if UNITY_EDITOR
using System.Linq;
using DevKit.Utils;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;

namespace JustUseMe.Shared.Localization
{
    public sealed class LocaleTableCollectionPostprocessor : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            bool hasRelevantAssetChange =
                HasAnyLocalizationTablePath(importedAssets) ||
                HasAnyLocalizationTablePath(deletedAssets) ||
                HasAnyLocalizationTablePath(movedAssets) ||
                HasAnyLocalizationTablePath(movedFromAssetPaths);

            if (!hasRelevantAssetChange)
                return;

            RefreshAllCollections();
        }

        private static bool HasAnyLocalizationTablePath(string[] paths)
        {
            if (paths == null || paths.Length == 0)
                return false;

            for (int i = 0; i < paths.Length; i++)
            {
                string path = paths[i];
                if (string.IsNullOrEmpty(path))
                    continue;

                if (AssetDatabase.GetMainAssetTypeAtPath(path) == typeof(StringTableCollection))
                    return true;
            }

            return false;
        }

        public static void RefreshAllCollections()
        {
            string[] guids = AssetDatabase.FindAssets($"t:{nameof(LocaleTableCollectionSO)}");
            if (guids.Length == 0)
                return;

            foreach (string guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                var collection = AssetDatabase.LoadAssetAtPath<LocaleTableCollectionSO>(assetPath);
                if (collection == null)
                    continue;

                collection.UpdateReferences();
                FLogger.LogGood($"Updated {nameof(LocaleTableCollectionSO)}: {collection.name}");
                EditorUtility.SetDirty(collection);
            }
        }
    }
}
#endif