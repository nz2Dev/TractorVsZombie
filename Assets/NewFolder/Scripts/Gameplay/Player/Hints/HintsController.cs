using UnityEngine;

public class HintsController {

    private readonly HintsView view;
    private readonly AimingController aimingController;

    private float manualControlDuration;
    private float fireInputDuration;
    private bool fireHintDisplayed;

    public HintsController(HintsView view, AimingController aimingController) {
        this.view = view;
        this.aimingController = aimingController;
        StartFireHint();
    }

    public void Update() {
        TryHideFireHint();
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

}
