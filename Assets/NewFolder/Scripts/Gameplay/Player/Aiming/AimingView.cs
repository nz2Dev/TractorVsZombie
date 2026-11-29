using UnityEngine;
using System.Collections.Generic;



public class AimingView {

    private GameObject aimVisuals;
    private bool hideCursorWhenAiming;
    private ReloadDisplay reloadDisplay;

    private readonly CameraManager cameraManager;

    public AimingView(CameraManager cameraManager) {
        this.cameraManager = cameraManager;
    }

    internal void SetAimVisuals(GameObject aimVisualsPrefab, bool hideCursorWhenAiming) {
        this.hideCursorWhenAiming = hideCursorWhenAiming;
        aimVisuals = GameObject.Instantiate(aimVisualsPrefab);
        aimVisuals.SetActive(false);
    }

    internal void SetAimVisible(bool visibility) {
        aimVisuals.SetActive(visibility);
        if (hideCursorWhenAiming) {
            Cursor.visible = !visibility;
        }
    }

    internal Ray GetCameraRay(Vector2 screenPoint) {
        return cameraManager.GetActiveCamera().ScreenPointToRay(screenPoint);
    }

    internal void UpdateAim(Vector3 aimPoint) {
        aimVisuals.transform.position = aimPoint;
    }

    internal void SetReloadDisplayPrefab(ReloadDisplay prefab) {
        reloadDisplay = GameObject.Instantiate(prefab);
    }

    internal void ShowWeaponReloads(List<WeaponState> weaponStates, Vector3 aimPoint) {
        var widgetStates = new List<ReloadWidgetState>(weaponStates.Count);
        foreach (var weaponState in weaponStates) {
            var progress = weaponState.cooldownRemaining / weaponState.cooldownDuration;
            widgetStates.Add(new ReloadWidgetState(weaponState.category.bulletImage, progress));
        }

        reloadDisplay.transform.position = aimPoint;
        reloadDisplay.SetStates(widgetStates);
    }

}
