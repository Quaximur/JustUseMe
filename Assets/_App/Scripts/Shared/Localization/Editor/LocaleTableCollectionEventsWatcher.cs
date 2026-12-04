#if UNITY_EDITOR
using DevKit.Utils;
using UnityEditor;
using UnityEditor.Localization;

namespace JustUseMe.Shared.Localization.Editor
{
    [InitializeOnLoad]
    public static class LocaleTableCollectionEventsWatcher
    {
        static LocaleTableCollectionEventsWatcher()
        {
            LocalizationEditorSettings.EditorEvents.CollectionRemoved -= OnCollectionRemoved;
            LocalizationEditorSettings.EditorEvents.CollectionRemoved += OnCollectionRemoved;

            LocalizationEditorSettings.EditorEvents.CollectionAdded -= OnCollectionAdded;
            LocalizationEditorSettings.EditorEvents.CollectionAdded += OnCollectionAdded;

            LocalizationEditorSettings.EditorEvents.CollectionModified -= OnCollectionModified;
            LocalizationEditorSettings.EditorEvents.CollectionModified += OnCollectionModified;
        }

        private static void OnCollectionRemoved(LocalizationTableCollection collection)
        {
            EditorApplication.delayCall += () => RefreshAllCollections();
        }

        private static void OnCollectionAdded(LocalizationTableCollection collection)
        {
            EditorApplication.delayCall += () => RefreshAllCollections();
        }

        private static void OnCollectionModified(object sender, LocalizationTableCollection collection)
        {
            EditorApplication.delayCall += () => RefreshAllCollections();
        }

        public static void RefreshAllCollections()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            string[] guids = AssetDatabase.FindAssets($"t:{nameof(LocaleTableCollectionSO)}");
            for (int i = 0; i < guids.Length; i++)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guids[i]);
                var target = AssetDatabase.LoadAssetAtPath<LocaleTableCollectionSO>(assetPath);
                if (target == null)
                    continue;
                    
                FLogger.LogGood($"Refreshing {target.name} LocaleTableCollectionSO");
                target.UpdateReferences();
                EditorUtility.SetDirty(target);
            }
        }
    }
}
#endif