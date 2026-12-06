using UnityEngine;
public class PlayerController {

    private readonly DrivingController drivingController;
    private readonly AssemblingController assemblingController;
    private readonly LoaderController loaderController;
    private readonly SelectingController selectingController;
    private readonly AimingController aimingController;
    private readonly CollectingController collectingController;
    private readonly CameraController cameraController;
    private readonly HintsController hintsController;

    public PlayerController(DrivingController drivingController, AssemblingController assemblingController, LoaderController loaderController,
        SelectingController selectingController, AimingController aimingController, 
        CollectingController collectingController, CameraController cameraController,
        HintsController hintsController) {
        
        this.drivingController = drivingController;
        this.assemblingController = assemblingController;
        this.loaderController = loaderController;
        this.selectingController = selectingController;
        this.aimingController = aimingController;
        this.collectingController = collectingController;
        this.cameraController = cameraController;
        this.hintsController = hintsController;
    }

    public bool HasUnits => assemblingController.ControlledUnitsCount > 0;
    public bool HasPosition => assemblingController.HasPosition;
    public Vector3 Position => assemblingController.HeadPosition;

    public void Setup(PlayerPrototype prototype) {     
        aimingController.Init(prototype.aimingPrototype);
        collectingController.Init(prototype.collectingPrototype);
        assemblingController.Init(prototype.assemblingPrototype);
        selectingController.Init(prototype.selectingPrototype);
        
        assemblingController.SpawnDriver(prototype.initialTruckPrototype);
        hintsController.Init(prototype.hintsPrototype);
        Vector3 directionStep = prototype.initialTruckPrototype.rotation * Vector3.back * 6;
        Vector3 platformPosition = prototype.initialTruckPrototype.position + directionStep;
        for (int i = 0; i < prototype.initialPlatformCount; i++) {
            assemblingController.AddPlatform(platformPosition, trueInFront_falseToTheEnd: false);
            platformPosition += directionStep;
        }
        
        selectingController.ResetDefaultSelection();
        // fix: this doesn't work, as assembling state is dirty before update is called
        foreach (var loadout in prototype.initialLoadouts ?? new LoadoutPrototype[0]) {
            // todo make it double buffered with request list or pending state inside
            loaderController.TryPlace(loadout);
        }
    }

    public void Update() {
        if (!HasUnits)
            return;
        
        assemblingController.Update();
        drivingController.Update();
        selectingController.Update();
        aimingController.Update();
        collectingController.Update();
        cameraController.Update();
        hintsController.Update();
    }

}
