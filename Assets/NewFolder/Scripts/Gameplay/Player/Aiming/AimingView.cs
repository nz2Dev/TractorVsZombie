using UnityEngine;

public class AimingView {

    private GameObject aimVisuals;
    private bool hideCursorWhenAiming;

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

}
