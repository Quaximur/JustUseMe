#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Localization.Tables;
using System.Linq;
using UnityEditor.UIElements;

namespace JustUseMe.Shared.Localization
{
    [CustomPropertyDrawer(typeof(ValidateTableAttribute))]
    public class ValidateTableDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var root = new VisualElement();
            root.style.flexGrow = 1;

            // Массивы/списки TableReference приходят сюда поэлементно
            // (Unity применяет drawer к каждому элементу массива).
            // Поэтому работаем с ОДНИМ TableReference.

            var mainRow = new VisualElement();
            mainRow.style.flexDirection = FlexDirection.Row;
            mainRow.style.alignItems = Align.Stretch;
            mainRow.style.flexGrow = 1;

            var tableField = new TextField(property.displayName)
            {
                value = GetTableName(property),
                userData = property.Copy()
            };
            tableField.style.flexGrow = 1;
            tableField.style.flexShrink = 1;
            tableField.AddToClassList("unity-base-field__aligned");

            var pickButton = new Button(() => ShowTablePicker(tableField))
            {
                text = "Pick"
            };
            pickButton.style.width = 24;
            pickButton.style.marginLeft = 0;
            pickButton.style.paddingLeft = 20;
            pickButton.style.paddingRight = 20;

            tableField.RegisterValueChangedCallback(evt =>
            {
                var prop = (SerializedProperty)tableField.userData;
                SetTableName(prop, evt.newValue);
                prop.serializedObject.ApplyModifiedProperties();
            });

            mainRow.Add(tableField);
            mainRow.Add(pickButton);
            root.Add(mainRow);

            // Строка со статусом
            var statusRow = new VisualElement();
            statusRow.style.flexDirection = FlexDirection.Row;
            statusRow.style.marginTop = 1;
            statusRow.style.marginLeft = 2;

            var statusLabel = new Label();
            statusLabel.style.unityFontStyleAndWeight = FontStyle.Italic;
            statusLabel.style.whiteSpace = WhiteSpace.Normal;
            statusRow.Add(statusLabel);
            root.Add(statusRow);

            void RefreshStatus()
            {
                UpdateStatus(statusLabel, property);
            }

            // отслеживаем внешние изменения
            root.TrackPropertyValue(property, _ =>
            {
                tableField.SetValueWithoutNotify(GetTableName(property));
                RefreshStatus();
            });
            root.schedule.Execute(RefreshStatus).StartingIn(0);

            return root;
        }

        private static void ShowTablePicker(TextField field)
        {
            var property = (SerializedProperty)field.userData;
            var currentName = GetTableName(property);

            var collections = LocalizationEditorSettings.GetStringTableCollections()
                .Cast<LocalizationTableCollection>()
                .Concat(LocalizationEditorSettings.GetAssetTableCollections())
                .ToList();

            var menu = new GenericMenu();
            if (collections.Count == 0)
            {
                menu.AddDisabledItem(new GUIContent("(нет таблиц в проекте)"));
            }
            else
            {
                menu.AddItem(new GUIContent("<None>"), string.IsNullOrEmpty(currentName), () =>
                {
                    field.value = string.Empty;
                });

                foreach (var collection in collections)
                {
                    var name = collection.TableCollectionName;
                    var isCurrent = name == currentName;
                    menu.AddItem(new GUIContent(name), isCurrent, () =>
                    {
                        field.value = name;
                    });
                }
            }
            menu.DropDown(field.worldBound);
        }

        private static void UpdateStatus(Label label, SerializedProperty property)
        {
            var name = GetTableName(property);

            label.text = string.Empty;
            label.style.color = new StyleColor(new Color(0.7f, 0.7f, 0.7f));

            if (string.IsNullOrEmpty(name))
            {
                label.text = "⚠️ Не выбрана";
                label.style.color = new StyleColor(new Color(1f, 0.85f, 0.3f));
                return;
            }

            var collection = LocalizationEditorSettings.GetStringTableCollection(name)
                          ?? (LocalizationTableCollection)LocalizationEditorSettings.GetAssetTableCollection(name);

            if (collection == null)
            {
                label.text = $"⚠️ Not found — таблица \"{name}\" отсутствует в проекте";
                label.style.color = new StyleColor(new Color(1f, 0.5f, 0.4f));
                return;
            }

            label.text = $"✓ {collection.TableCollectionName}";
            label.style.color = new StyleColor(new Color(0.6f, 0.85f, 0.6f));
        }

        // TableReference хранит имя в m_TableCollectionName
        private static string GetTableName(SerializedProperty prop)
        {
            var nameProp = prop.FindPropertyRelative("m_TableCollectionName");
            return nameProp?.stringValue ?? string.Empty;
        }

        private static void SetTableName(SerializedProperty prop, string name)
        {
            var nameProp = prop.FindPropertyRelative("m_TableCollectionName");
            if (nameProp == null) return;
            nameProp.stringValue = name ?? string.Empty;

            // TableReference также хранит guid локали (если был выбран asset)
            var guidProp = prop.FindPropertyRelative("m_TableCollectionNameGuidString");
            if (guidProp != null)
                guidProp.stringValue = string.Empty;
        }
    }
}
#endif