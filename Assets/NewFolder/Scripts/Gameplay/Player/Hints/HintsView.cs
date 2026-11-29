using UnityEngine.UIElements;

public class HintsView {

    private readonly VisualElement fireHint;
    private readonly VisualElement selectionHint;

    public HintsView(UIDocument uiDocument) {
        var root = uiDocument.rootVisualElement;
        fireHint = root.Q<VisualElement>("mouse-control-instructions");
        selectionHint = root.Q<VisualElement>("weapon-selection-instructions");
        SetFireHintDisplayed(false);
        SetSelectionHintDisplayed(false);
    }

    public void SetFireHintDisplayed(bool displayed) {
        fireHint.style.display = displayed ? DisplayStyle.Flex : DisplayStyle.None;
    }

    public void SetSelectionHintDisplayed(bool displayed) {
        selectionHint.style.display = displayed ? DisplayStyle.Flex : DisplayStyle.None;
    }

}
