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
    private ReloadWidget reloadWidget;
    private ReloadWidget reloadWidgetPrefab;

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

    internal void SetReloadWidgetPrefab(ReloadWidget prefab) {
        reloadWidgetPrefab = prefab;
    }

    internal void UpdateReloadWidgets(IReadOnlyList<ReloadWidgetState> states, Vector3 aimPoint) {
        if (reloadWidgetPrefab == null)
            return;

        if (reloadWidget == null)
            reloadWidget = GameObject.Instantiate(reloadWidgetPrefab);

        reloadWidget.transform.position = aimPoint + Vector3.up * 0.05f;
        reloadWidget.SetStates(states);
    }

}
