using UnityEngine;
using System.Collections.Generic;

public struct ReloadWidgetState {
    public readonly WeaponCategory category;
    public readonly float progress;
    public readonly float cooldownDuration;
    public readonly float cooldownRemaining;

    public ReloadWidgetState(WeaponCategory category, float progress, float cooldownDuration, float cooldownRemaining) {
        this.category = category;
        this.progress = progress;
        this.cooldownDuration = cooldownDuration;
        this.cooldownRemaining = cooldownRemaining;
    }
}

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

    internal void UpdateReloadDisplay(IReadOnlyList<ReloadWidgetState> states, Vector3 aimPoint) {
        reloadDisplay.transform.position = aimPoint;
        reloadDisplay.SetStates(states);
    }

}
