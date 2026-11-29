using UnityEngine;
using System.Collections.Generic;



public class AimingView {

    private readonly CameraManager cameraManager;
    private bool hideCursorWhenAiming;
    private AimingDisplay display;

    public AimingView(CameraManager cameraManager) {
        this.cameraManager = cameraManager;
    }

    public void SetDisplayPrefab(AimingDisplay prefab, bool hideCursorWhenAiming) {
        this.hideCursorWhenAiming = hideCursorWhenAiming;
        display = GameObject.Instantiate(prefab);
    }

    public void ShowAiming(bool show) {
        display.gameObject.SetActive(show);
        if (hideCursorWhenAiming)
            Cursor.visible = !show;
    }

    public void UpdateAimPoint(Vector3 aimPoint) {
        display.transform.position = aimPoint;
    }

    public void ShowWeaponReloads(List<WeaponState> weaponStates) {
        var widgetStates = new List<ReloadWidgetState>(weaponStates.Count);
        foreach (var weaponState in weaponStates) {
            var progress = weaponState.cooldownRemaining / weaponState.cooldownDuration;
            widgetStates.Add(new ReloadWidgetState(weaponState.category.bulletImage, progress));
        }
        display.SetReloadStates(widgetStates);
    }

    public Ray GetCameraRay(Vector2 screenPoint) {
        return cameraManager.GetActiveCamera().ScreenPointToRay(screenPoint);
    }

}
