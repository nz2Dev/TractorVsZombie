using System.Collections.Generic;

using UnityEngine;

public class HintsController {

    private readonly HintsView view;
    private readonly AimingController aimingController;
    private readonly SelectingController selectingController;
    private readonly HashSet<WeaponCategory> trackedSelectedCategories = new();

    private float manualControlDuration;
    private float fireInputDuration;
    private bool fireHintDisplayed;
    private bool selectionHintDisplayed;
    private bool selectionHintShown;
    private int selectedCategoryChanges;

    public HintsController(HintsView view, AimingController aimingController, 
        SelectingController selectingController) {
        this.view = view;
        this.aimingController = aimingController;
        this.selectingController = selectingController;
        StartFireHint();
    }

    public void Update() {
        TryHideFireHint();
        TryShowSelectionHint();
        TryHideSelectionHint();
    }

    private void StartFireHint() {
        manualControlDuration = 0f;
        fireInputDuration = 0f;
        fireHintDisplayed = true;
        view.SetFireHintDisplayed(true);
    }

    private void TryHideFireHint() {
        if (!fireHintDisplayed)
            return;

        if (aimingController.HasManuallyControlledWeapons)
            manualControlDuration += Time.deltaTime;
        if (aimingController.IsFireInputActive)
            fireInputDuration += Time.deltaTime;

        if (manualControlDuration >= 1f && fireInputDuration >= 1f) {
            fireHintDisplayed = false;
            view.SetFireHintDisplayed(false);
        }
    }

    private void TryShowSelectionHint() {
        if (selectionHintShown || selectingController.SelectionCategoryCount <= 1)
            return;

        selectionHintDisplayed = true;
        selectionHintShown = true;
        trackedSelectedCategories.Clear();
        trackedSelectedCategories.UnionWith(selectingController.SelectedCategories);
        view.SetSelectionHintDisplayed(true);
    }

    private void TryHideSelectionHint() {
        if (!selectionHintDisplayed ||
            trackedSelectedCategories.SetEquals(selectingController.SelectedCategories))
            return;

        trackedSelectedCategories.Clear();
        trackedSelectedCategories.UnionWith(selectingController.SelectedCategories);
        selectedCategoryChanges++;

        if (selectedCategoryChanges >= 4) {
            selectionHintDisplayed = false;
            view.SetSelectionHintDisplayed(false);
        }
    }

}
