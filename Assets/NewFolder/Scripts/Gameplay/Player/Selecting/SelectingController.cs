using System;
using System.Collections.Generic;
using System.Linq;

using NUnit.Framework;

using UnityEngine;

public class SelectingController {
    
    private readonly PlatformUI platformUI;
    private readonly TruckUI truckUI;
    private readonly AssemblingController assemblingController;
    private readonly PlatformController platformController;
    private readonly TruckController truckController;
    private readonly AimingController aimingController;

    private readonly SelectingView view;
    private readonly SelectingModel model;
    private SelectionPrototype prototype;

    public SelectingController(SelectingView view, PlatformUI platformUI,
        TruckUI truckUI, AssemblingController assemblingController,
        PlatformController platformController, TruckController truckController, AimingController aimingController) {
        this.view = view;
        this.platformUI = platformUI;
        this.truckUI = truckUI;
        this.assemblingController = assemblingController;
        this.platformController = platformController;
        this.truckController = truckController;
        this.aimingController = aimingController;
        model = new();
    }

    public IReadOnlyList<SelectionOption> Options => model.Options;
    public IReadOnlyList<SelectionOption> SelectedOptions => model.SelectedOptions;
    public int SelectionCategoryCount => model.Categories.Count;
    public IReadOnlyList<WeaponCategory> SelectedCategories => model.SelectedCategories;
    public bool HasSelection => model.SelectedOptions.Count > 0;

    public void Init(SelectionPrototype prototype) {
        this.prototype = prototype;
    }

    public void ResetDefaultSelection() {
        model.SelectionResetRequested = true;
    }

    public void Update() {
        var onStateChanged = false;
        SynchronizeOptions(ref onStateChanged);
        CheckSelectionReset(ref onStateChanged);
        ReadInput(ref onStateChanged);
        if (onStateChanged) {
            OnSelectionChanged();
        }
    }

    private void CheckSelectionReset(ref bool onStateChanged) {
        if (model.SelectionResetRequested) {
            model.SelectionResetRequested = false;
            model.SelectedCategories.Clear();
            onStateChanged = true;
            if (prototype.selectFirstCategoryByDefault && model.Categories.Count > 0) {
                model.SelectedCategories.Add(model.Categories[0]);
                model.SelectedCategoryState = 0 + (prototype.mouseWheelIncludesUnselectedState ? 1 : 0);
            }
        }
    }

    private void SynchronizeOptions(ref bool onStateChanged) {
        var availableOptions = new List<SelectionOption>();
        foreach (var platformId in assemblingController.ControlledPlatformIds)
            availableOptions.Add(new SelectionOption(platformId, SelectionEntityType.Platform));
        if (assemblingController.HasTruckControlled)
            availableOptions.Add(SelectionOption.TruckOption);

        Diff.ComputeDiff(model.Options, availableOptions, out var addedOptions, out var removedOptions);
        model.Options.Clear();
        model.Options.AddRange(availableOptions);

        var availableCategories = new HashSet<WeaponCategory>();
        var optionCategoriesCount = 0;
        foreach (var item in availableOptions) {
            var category = GetOptionCategory(item);
            if (category != null) {
                availableCategories.Add(category);
                optionCategoriesCount++;
            }
        }

        bool optionCategoriesChanged = optionCategoriesCount != model.OptionsWithCategoryCount;
        model.OptionsWithCategoryCount = optionCategoriesCount;
        
        Diff.ComputeDiff(model.Categories, availableCategories, out var addedCategories, out var removedCategories);
        foreach (var category in removedCategories) {
            model.Categories.Remove(category);
            view.RemoveCategory(category);
        }
        foreach (var category in addedCategories) {
            model.Categories.Add(category);
            view.AddCategory(category, prototype.listItemTreeAsset, category.weaponImage);
        }
        
        model.SelectedCategories.RemoveAll(category => !model.Categories.Contains(category));
        foreach (var category in model.Categories) {
            view.UpdateCategoryOptionsCount(category, CountCategoryOptions(category));
        }

        if (model.Categories.Count == 0) {
            model.SelectedCategoryState = 0;
        } else if (model.SelectedCategoryState > model.Categories.Count) {
            model.SelectedCategoryState = model.Categories.Count;
        }
        
        if (addedCategories.Count > 0 || removedCategories.Count > 0 || 
            addedOptions.Count > 0 || removedOptions.Count > 0 || optionCategoriesChanged) {
            onStateChanged = true;
        }
    }

    private void ReadInput(ref bool onStateChanged) {
        if (ReadMouseWheelDelta(out var wheelDelta)) {
            var statesCount = model.Categories.Count +
                (prototype.mouseWheelIncludesUnselectedState ? 1 : 0);
            
            if (statesCount > 0) {
                onStateChanged = true;
                var direction = wheelDelta > 0 ? 1 : -1;
                model.SelectedCategoryState =
                    (model.SelectedCategoryState + direction + statesCount)
                    % statesCount;

                model.SelectedCategories.Clear();
                var selectedIndex = model.SelectedCategoryState - (prototype.mouseWheelIncludesUnselectedState ? 1 : 0);
                if (selectedIndex >= 0) {
                    model.SelectedCategories.Add(model.Categories[selectedIndex]);
                }
            }
        }

        if (ReadSelectionIndexPressed(out var pressedIndex)) {
            onStateChanged = true;
            if (pressedIndex < model.Categories.Count) {
                var pressedCategory = model.Categories[pressedIndex];
                if (!model.SelectedCategories.Remove(pressedCategory)) {
                    model.SelectedCategories.Add(pressedCategory);
                    model.SelectedCategoryState = pressedIndex;
                }
            }
        }

        if (ReadSelectAllPressed()) {
            onStateChanged = true;
            model.SelectedCategories.Clear();
            model.SelectedCategories.AddRange(model.Categories);
        }

        var previousActivation = model.SelectionActivated;
        var activationInput = ReadActivationKey();
        model.SelectionActivated = activationInput;
        if (previousActivation != activationInput) {
            onStateChanged = true;
        }
    }

    private void OnSelectionChanged() {
        model.SelectedOptions.Clear();
        foreach (var option in model.Options) {
            var optionCategory = GetOptionCategory(option);
            if (model.SelectedCategories.Contains(optionCategory)) {
                model.SelectedOptions.Add(option);
            }
        }

        foreach (var option in model.Options) {
            if (option.entityType == SelectionEntityType.Platform) {
                if (IsSelected(option)) {
                    if (model.SelectionActivated) {
                        platformUI.ShowActiveOutline(option.entityId);
                        platformUI.ShowSelectionHighlightActivated(option.entityId);
                    } else {
                        platformUI.ShowSelectedOutline(option.entityId);
                        platformUI.ShowSelectionHighlight(option.entityId, true);
                    }
                } else {
                    platformUI.ShowNoOutline(option.entityId);
                    platformUI.ShowSelectionHighlight(option.entityId, false);
                }
            } else {
                if (IsSelected(option)) {
                    if (model.SelectionActivated) {
                        truckUI.ShowActiveOutline();
                        truckUI.ShowSelectionHighlightActivated();
                    } else {
                        truckUI.ShowSelectedOutline();
                        truckUI.ShowSelectionHighlight(true);
                    }
                } else {
                    truckUI.ShowNoOutline();
                    truckUI.ShowSelectionHighlight(false);
                }
            }
        }    

        view.ShowNoOptionSelected();
        foreach (var category in model.SelectedCategories) {
            if (model.SelectionActivated) {
                view.ShowCategoryActivated(category);
            } else {
                view.ShowCategorySelected(category);
            }
        }

        if (model.SelectionActivated) {
            aimingController.SetManuallyControlled(
                model.SelectedOptions
                    .Select(GetOptionWeaponId));
            aimingController.SetAutoControlled(
                model.Options
                    .Where(option => !model.SelectedOptions.Contains(option))
                    .Select(GetOptionWeaponId)
                    .Where(weaponId => weaponId >= 0));
        } else {
            aimingController.SetManuallyControlled(Enumerable.Empty<int>());
            aimingController.SetAutoControlled(
                model.Options
                    .Select(GetOptionWeaponId)
                    .Where(weaponId => weaponId >= 0));
        }
    }

    private int CountCategoryOptions(WeaponCategory category) {
        return model.Options.Count(option => GetOptionCategory(option) == category);
    }

    private bool IsSelected(SelectionOption option) 
        => model.SelectedOptions.Contains(option);

    private int GetOptionWeaponId(SelectionOption option) {
        if (option.entityType == SelectionEntityType.Platform) {
            var platfomrState = platformController.ReadPlatformState(option.entityId);
            return platfomrState.hasLoadout ? platfomrState.loadoutState.weaponId : -1;
        } else if (option.entityType == SelectionEntityType.Truck) {
            return truckController.ReadState().attachmentState.weaponId;
        } else {
            throw new Exception();
        }
    }

    private WeaponCategory GetOptionCategory(SelectionOption option) {
        if (option.entityType == SelectionEntityType.Platform) {
            var platformState = platformController.ReadPlatformState(option.entityId);
            if (!platformState.hasLoadout) {
                return null;
            }
            return platformState.loadoutState.weaponState.category;
        } else {
            var truckState = truckController.ReadState();
            return truckState.attachmentState.weaponState.category;
        }
    }

    internal bool ReadSelectionIndexPressed(out int index) {
        var zeroIndexPressed = Input.GetKeyDown(KeyCode.Alpha1);
        var firstIndexPressed = Input.GetKeyDown(KeyCode.Alpha2);
        var secondIndexPressed = Input.GetKeyDown(KeyCode.Alpha3);
        index = -1;
        if (zeroIndexPressed) index = 0;
        else if (firstIndexPressed) index = 1;
        else if (secondIndexPressed) index = 2;
        return index >= 0;
    }

    private bool ReadMouseWheelDelta(out float delta) {
        delta = Input.mouseScrollDelta.y;
        return delta != 0;
    }

    private bool ReadActivationKey() {
        return Input.GetKey(KeyCode.Mouse1);
    }

    private bool ReadSelectAllPressed() {
        return Input.GetMouseButtonDown(2);
    }

}
