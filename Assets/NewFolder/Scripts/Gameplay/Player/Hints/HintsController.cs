using System;
using System.Collections.Generic;

using UnityEngine;

public class HintsController {

    private readonly HintsView view;
    private readonly AimingController aimingController;
    private readonly SelectingController selectingController;
    private readonly DrivingController drivingController;
    private readonly HashSet<WeaponCategory> trackedSelectedCategories = new();
    private HintsPrototype prototype;

    private bool drivingHintShown;
    private bool drivingHintDisplayed;
    private float drivingInputDuration;
    private float manualControlDuration;
    private float fireInputDuration;
    private bool fireHintDisplayed;
    private bool fireHintShown;
    private bool selectionHintDisplayed;
    private bool selectionHintShown;
    private int selectedCategoryChanges;

    public HintsController(HintsView view, AimingController aimingController,
        SelectingController selectingController, DrivingController drivingController) {
        this.view = view;
        this.aimingController = aimingController;
        this.selectingController = selectingController;
        view.SetFireHintDisplayed(false);
        view.SetSelectionHintDisplayed(false);
        this.drivingController = drivingController;
    }

    internal void Init(HintsPrototype hintsPrototype) {
        this.prototype = hintsPrototype;
    }

    public void Update() {
        if (Application.isEditor && !prototype.showHintsInDev)
            return;
        
        if (prototype.enableDrivingHint) {
            TryShowDrivingHint();
            TryHideDrivingHint();
        }
        if (prototype.enableFireHint) {
            TryShowFireHint();
            TryHideFireHint();
        }
        if (prototype.enableSelectionHint) {
            TryShowSelectionHint();
            TryHideSelectionHint();
        }
    }

    private void TryShowDrivingHint() {
        if (drivingHintShown)
            return;

        drivingInputDuration = 0f;
        view.ShowDrivingHint(prototype.drivingDisplayPrefab);
        drivingHintShown = true;
        drivingHintDisplayed = true;
    }

    private void TryHideDrivingHint() {
        if (!drivingHintDisplayed)
            return;
        
        view.UpdateDrivingHintPose(drivingController.DriverPosition, drivingController.DriverForward);
        if (drivingController.AnyDrivingInputPressed)
            drivingInputDuration += Time.deltaTime;

        if (drivingInputDuration > prototype.drivingHintDisplayDuration) {
            drivingHintDisplayed = false;
            view.RemoveDrivingHint();
        }
    }

    private void TryShowFireHint() {
        if (fireHintShown)
            return;
        
        if (selectingController.SelectionCategoryCount > 0) {
            fireHintShown = true;
            fireHintDisplayed = true;
            view.SetFireHintDisplayed(true);
            manualControlDuration = 0f;
            fireInputDuration = 0f;
        }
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
        if (selectionHintShown)
            return;

        if (selectingController.SelectionCategoryCount > 1) {
            selectionHintShown = true;
            selectionHintDisplayed = true;
            view.SetSelectionHintDisplayed(true);
            trackedSelectedCategories.Clear();
            trackedSelectedCategories.UnionWith(selectingController.SelectedCategories);
        }
    }

    private void TryHideSelectionHint() {
        if (!selectionHintDisplayed)
            return;

        if (!trackedSelectedCategories.SetEquals(selectingController.SelectedCategories)) {
            trackedSelectedCategories.Clear();
            trackedSelectedCategories.UnionWith(selectingController.SelectedCategories);
            selectedCategoryChanges++;

            if (selectedCategoryChanges >= 2) {
                selectionHintDisplayed = false;
                view.SetSelectionHintDisplayed(false);
            }
        }
    }

}
