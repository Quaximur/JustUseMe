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
                _button.style.height = Length.Percent(100);

                Add(_button);
            }
        }

        public void BindProperty(SerializedProperty property)
        {
            ObjectField.BindProperty(property);
        }
    }
}
#endif