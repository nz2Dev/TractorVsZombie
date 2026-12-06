using UnityEngine;

public class DrivingController {
    
    private readonly TruckController truckController;
    private readonly PlatformController platformController;
    private readonly VehicleSystem vehicleSystem;

    private readonly AssemblingController assemblingController;
    private DrivingInput input;
    private VehicleState truckVehicleState;

    public Vector3 DriverPosition => truckVehicleState.pose.position;
    public Vector3 DriverForward => truckVehicleState.pose.rotation * Vector3.forward;
    public bool AnyDrivingInputPressed 
        => Mathf.Abs(input.direction) > float.Epsilon
        || Mathf.Abs(input.steering) > float.Epsilon;

    public DrivingController(TruckController truckController, VehicleSystem vehicleSystem, PlatformController platformController,
        AssemblingController assemblingController) {
        this.truckController = truckController;
        this.vehicleSystem = vehicleSystem;
        this.platformController = platformController;
        this.assemblingController = assemblingController;
    }

    public void Update() {
        if (!truckController.UnitExist) {
            return;
        }
        ReadDrivingInput();
        ReadVehicleState();
        ApplyDrivingInput();
    }

    private void ReadVehicleState() {
        truckVehicleState = vehicleSystem.ReadState(truckController.ReadVehicleId());
    }

    private void ReadDrivingInput() {
        input = new DrivingInput {
            direction = Input.GetAxis("Vertical"),
            steering = Input.GetAxis("Horizontal"),
            boost = Input.GetKey(KeyCode.Space),
        };
    }

    private void ApplyDrivingInput() {
        float gasThrottle;
        float brakesThrottle;
        if (input.direction > 0) {
            gasThrottle = Mathf.Clamp01(input.direction);
            brakesThrottle = 0;
        } else {
            var forward = truckVehicleState.pose.rotation * Vector3.forward;
            var velocityTowardFront = Vector3.Dot(forward, truckVehicleState.pose.velocity) > 0.1;
            if (velocityTowardFront) {
                gasThrottle = 0;
                brakesThrottle = Mathf.Abs(input.direction);
            } else {
                gasThrottle = input.direction;
                brakesThrottle = 0;
            }
        }

        var truckVehicleId = truckController.ReadVehicleId();
        var boostMultiplier = input.boost ? 2f : 1f;
        vehicleSystem.SetGas(truckVehicleId, gasThrottle * boostMultiplier);
        vehicleSystem.SetBrakes(truckVehicleId, brakesThrottle);
        vehicleSystem.SetSteer(truckVehicleId, input.steering);

        foreach (var platformId in assemblingController.ControlledPlatformIds) {
            var vehicleId = platformController.ReadVehicleId(platformId);
            vehicleSystem.SetPowertrain(vehicleId, gasThrottle, brakesThrottle);
        }
    }

}
