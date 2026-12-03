#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Localization.Tables;
using UnityEditor.UIElements;

namespace JustUseMe.Shared.Localization
{
    [CustomPropertyDrawer(typeof(ValidateTableAttribute))]
    public class ValidateTableDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var root = new VisualElement
            {
                style = { flexDirection = FlexDirection.Row, alignItems = Align.Center }
            };

            // Поле для самого TableReference
            var field = new PropertyField(property);
            field.style.flexGrow = 1;
            root.Add(field);

            // Warning справа
            var warning = new HelpBox(string.Empty, HelpBoxMessageType.Warning)
            {
                style = { display = DisplayStyle.None, marginLeft = 4, flexShrink = 0 }
            };
            root.Add(warning);

            void Update()
            {
                if (IsValid(property))
                {
                    warning.style.display = DisplayStyle.None;
                }
                else
                {
                    warning.style.display = DisplayStyle.Flex;
                    warning.text = $"Таблица \"{GetTableName(property)}\" не найдена.";
                }
            }

            root.TrackPropertyValue(property, _ => Update());
            root.schedule.Execute(Update).StartingIn(0);

            return root;
        }

        private static string GetTableName(SerializedProperty prop)
        {
            var nameProp = prop.FindPropertyRelative("m_TableCollectionName");
            if (nameProp != null && !string.IsNullOrEmpty(nameProp.stringValue))
                return nameProp.stringValue;

            if (prop.boxedValue is TableReference tableRef)
                return tableRef.TableCollectionName ?? "<пусто>";

            return "<пусто>";
        }

        private static bool IsValid(SerializedProperty prop)
        {
            if (prop.boxedValue is not TableReference tableRef) return false;

            var name = tableRef.TableCollectionName;
            if (string.IsNullOrEmpty(name)) return false;

            return LocalizationEditorSettings.GetStringTableCollection(name) != null
                || LocalizationEditorSettings.GetAssetTableCollection(name) != null;
        }
    }
}
#endif