#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.UIElements;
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

            tableField.RegisterValueChangedCallback(evt =>
            {
                var prop = (SerializedProperty)tableField.userData;
                SetTableName(prop, evt.newValue);
                prop.serializedObject.ApplyModifiedProperties();
            });

            mainRow.Add(tableField);

            var statusLabel = new Label();
            statusLabel.style.unityFontStyleAndWeight = FontStyle.Italic;
            statusLabel.style.whiteSpace = WhiteSpace.Normal;

            void RefreshStatus()
            {
                UpdateStatus(statusLabel, property);
            }

            var pickerControlID = 0;
            var pickButton = new IMGUIContainer(() =>
            {
                if (GUILayout.Button("Pick", GUILayout.Width(50), GUILayout.Height(EditorGUIUtility.singleLineHeight)))
                {
                    pickerControlID = GUIUtility.GetControlID(FocusType.Passive);

                    EditorGUIUtility.ShowObjectPicker<StringTableCollection>(
                        null,
                        false,
                        string.Empty,
                        pickerControlID
                    );
                }

                var evt = Event.current;

                if (evt.type == EventType.ExecuteCommand &&
                    EditorGUIUtility.GetObjectPickerControlID() == pickerControlID)
                {
                    if (evt.commandName == "ObjectSelectorUpdated")
                    {
                        var picked = EditorGUIUtility.GetObjectPickerObject() as StringTableCollection;

                        if (picked != null)
                        {
                            Debug.Log($"Picked table: {picked.TableCollectionName}");
                            var prop = (SerializedProperty)tableField.userData;

                            SetTableName(prop, picked.TableCollectionName);
                            prop.serializedObject.ApplyModifiedProperties();

                            tableField.SetValueWithoutNotify(picked.TableCollectionName);
                            RefreshStatus();
                        }
                    }
                }
            });

            pickButton.style.width = 50;
            pickButton.style.flexShrink = 0;

            tableField.Add(pickButton);
            root.Add(mainRow);

            var statusRow = new VisualElement();
            statusRow.style.flexDirection = FlexDirection.Row;
            statusRow.style.marginTop = 1;
            statusRow.style.marginLeft = 2;

            statusRow.Add(statusLabel);
            root.Add(statusRow);

            RefreshStatus();
            return root;
        }

        private static void UpdateStatus(Label label, SerializedProperty property)
        {
            var name = GetTableName(property);

            label.text = string.Empty;
            label.style.color = new StyleColor(new Color(0.7f, 0.7f, 0.7f));

            if (string.IsNullOrEmpty(name))
            {
                label.text = "⚠️ Not selected";
                label.style.color = new StyleColor(new Color(1f, 0.85f, 0.3f));
                return;
            }

            var collection = LocalizationEditorSettings.GetStringTableCollection(name)
                          ?? (LocalizationTableCollection)LocalizationEditorSettings.GetAssetTableCollection(name);

            if (collection == null)
            {
                label.text = $"⚠️ \"{name}\" Not found";
                label.style.color = new StyleColor(new Color(1f, 0.5f, 0.4f));
                return;
            }

            label.text = $"✓ {collection.TableCollectionName}";
            label.style.color = new StyleColor(new Color(0.6f, 0.85f, 0.6f));
        }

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

            var guidProp = prop.FindPropertyRelative("m_TableCollectionNameGuidString");
            if (guidProp != null)
                guidProp.stringValue = string.Empty;
        }
    }
}
#endif