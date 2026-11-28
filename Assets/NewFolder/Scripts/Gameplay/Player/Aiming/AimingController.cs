using System;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;

public class AimingController {

    private readonly HitboxSystem hitboxSystem;
    private readonly CollisionService collisionService;
    private readonly WeaponController weaponController;

    private readonly AimingView view;
    private readonly AimingModel model;

    public AimingController(AimingView view, WeaponController weaponController, 
        HitboxSystem hitboxSystem, CollisionService collisionService) {
        this.view = view;
        this.weaponController = weaponController;
        this.hitboxSystem = hitboxSystem;
        this.collisionService = collisionService;
        model = new AimingModel();
    }

    public void Init(AimingPrototype prototype) {
        view.SetAimVisuals(prototype.aimVisualsPrefab, prototype.hideCursorWhenVisible);
    }

    public void Update() {
        UpdateAimVisibility();
        ComputeAimInput();
        ComputeFireInput();
        OperateWeapons();
    }

    private void UpdateAimVisibility() {
        view.SetAimVisible(model.ManuallyControlledWeapons.Count > 0);
    }

    public void SetAutoControlled(IEnumerable<int> weaponIds) {
        model.AutoControlledWeapons.Clear();
        model.AutoControlledWeapons.AddRange(weaponIds);
    }

    public void SetManuallyControlled(IEnumerable<int> weaponIds) {
        model.ManuallyControlledWeapons.Clear();
        model.ManuallyControlledWeapons.AddRange(weaponIds);
    }

    private void ComputeAimInput() {
        var mousePosition = Input.mousePosition;
        var mouseRay = view.GetCameraRay(mousePosition);
        var mouseHitPoint = collisionService.GetGroundHitPosition(mouseRay);
        model.AimInput = new TopDownAimInput {
            position = mouseHitPoint,
            // direction = (mouseHitPoint - assemblingController.HeadPosition).normalized,
            height = 1
        };
        view.UpdateAim(model.AimInput.position);
    }

    private void ComputeFireInput() {
        model.FireInput = Input.GetMouseButton(0);
    }

    private void OperateWeapons() {
        foreach (var weaponId in model.AutoControlledWeapons) {
            var weaponState = weaponController.ReadWeaponState(weaponId);
            var weaponFaction = weaponController.ReadWeaponFaction(weaponId);
            OperateAutomatically(weaponId, weaponState, weaponFaction);
        }

        foreach (var weaponId in model.ManuallyControlledWeapons) {
            OperateFromInput(weaponId);
        }
    }

    private void OperateFromInput(int weaponId) {
        weaponController.AimWeapon(weaponId, model.AimInput.position + Vector3.up * model.AimInput.height);
        if (model.FireInput) {
            weaponController.Fire(weaponId);
        }
    }

    private void OperateAutomatically(int weaponId, WeaponState weaponState, FactionState factionState) {
        var searchFaction = !factionState.alie;
        if (hitboxSystem.QueryNearest(weaponState.position, searchFaction, out var nearestHitboxId)) {
            var nearestPosition = hitboxSystem.GetPosition(nearestHitboxId);
            var reachability = weaponState.aimConfig.range;
            if ((nearestPosition - weaponState.position).sqrMagnitude > reachability * reachability)
                return;

            weaponController.AimWeapon(weaponId, nearestPosition + 0.5f * Vector3.up);
            weaponController.Fire(weaponId);
        }
    }

}
