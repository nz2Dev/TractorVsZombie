using UnityEngine;

public class AimingView {
    
    private GameObject aimVisuals;

    private readonly CameraManager cameraManager;

    public AimingView(CameraManager cameraManager) {
        this.cameraManager = cameraManager;
    }

    internal void SetAimVisuals(GameObject aimVisualsPrefab) {
        aimVisuals = GameObject.Instantiate(aimVisualsPrefab);
        aimVisuals.SetActive(false);
    }

    internal void SetAimVisible(bool visible) {
        aimVisuals.SetActive(visible);
    }

    internal Ray GetCameraRay(Vector2 screenPoint) {
        return cameraManager.GetActiveCamera().ScreenPointToRay(screenPoint);
    }

    internal void UpdateAim(Vector3 aimPoint) {
        aimVisuals.transform.position = aimPoint;
    }

}
