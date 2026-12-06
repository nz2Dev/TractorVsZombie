using UnityEngine;
using UnityEngine.UIElements;

public class HintsView {

    private readonly VisualElement fireHint;
    private readonly VisualElement selectionHint;
    private DrivingInputDisplay drivingHintDisplay;

    public HintsView(UIDocument uiDocument) {
        var root = uiDocument.rootVisualElement;
        fireHint = root.Q<VisualElement>("mouse-control-instructions");
        selectionHint = root.Q<VisualElement>("weapon-selection-instructions");
    }

    public void SetFireHintDisplayed(bool displayed) {
        fireHint.style.display = displayed ? DisplayStyle.Flex : DisplayStyle.None;
    }

    public void SetSelectionHintDisplayed(bool displayed) {
        selectionHint.style.display = displayed ? DisplayStyle.Flex : DisplayStyle.None;
    }

    public void ShowDrivingHint(DrivingInputDisplay prefab) {
        drivingHintDisplay = GameObject.Instantiate(prefab);
    }

    public void UpdateDrivingHintPose(Vector3 position, Vector3 forward) {
        if (drivingHintDisplay != null) 
            drivingHintDisplay.SetPose(position, forward);
    }

    public void RemoveDrivingHint() {
        if (drivingHintDisplay == null) 
            return;

        GameObject.Destroy(drivingHintDisplay.gameObject);
        drivingHintDisplay = null;
    }

}
