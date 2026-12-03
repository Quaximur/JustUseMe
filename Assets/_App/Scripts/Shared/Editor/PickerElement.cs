#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace JustUseMe.Shared.Editor
{
    public class PickerElement : VisualElement
    {
        public ObjectField ObjectField { get; private set; }
        public VisualElement PickerButton => _button;

        public Object Value
        {
            get => ObjectField.value;
            set => ObjectField.SetValueWithoutNotify(value);
        }

        private readonly VisualElement _button;

        public PickerElement()
        {
            ObjectField = new ObjectField
            {
                objectType = typeof(Object),
                allowSceneObjects = false
            };
            ObjectField.style.display = DisplayStyle.None;

            Add(ObjectField);

            if (ObjectField.childCount > 0 && ObjectField[0].childCount > 1)
            {
                _button = ObjectField[0][1];

                _button.style.flexGrow = 0;
                _button.style.flexShrink = 0;
                _button.style.width = 20;
                Add(_button);
            }
            else
            {
                Debug.LogWarning("JustPickerElement: Could not find the picker button in the ObjectField. The internal structure of ObjectField may have changed.");
            }
        }

        public void BindProperty(SerializedProperty property)
        {
            ObjectField.BindProperty(property);
        }
    }
}
#endif