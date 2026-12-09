#if UNITY_EDITOR
using AncientLoot.Editor.UIInternals;
using UnityEditor;
using UnityEngine;

namespace AncientLoot.Editor.Internals
{
    internal class UIBuilderToolbarInit
    {
        [InitializeOnLoadMethod]
        private static void ModifyAddUssPath()
        {
            UIBuilderExtension.ModifyAddUssPath($"{Application.dataPath}/_App/UIToolkit");
        }
        
        [InitializeOnLoadMethod]
        private static void ModifyCreateNewUssPath()
        {
            UIBuilderExtension.ModifyCreateUssPath($"{Application.dataPath}/_App/UIToolkit");
        }
    }
}
#endif