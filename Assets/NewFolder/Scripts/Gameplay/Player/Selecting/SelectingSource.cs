using System;

using UnityEngine.UIElements;

[Serializable]
public struct SelectingSource {
    
    public VisualTreeAsset optionTemplate;
    public bool mouseWheelIncludesUnselectedState;
    public bool selectFirstCategoryByDefault;

    public SelectionPrototype Get() {
        return new SelectionPrototype {
            listItemTreeAsset = optionTemplate,
            mouseWheelIncludesUnselectedState = mouseWheelIncludesUnselectedState,
            selectFirstCategoryByDefault = selectFirstCategoryByDefault,
        };
    }
}
