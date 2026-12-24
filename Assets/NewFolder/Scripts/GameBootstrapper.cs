
using System.Collections;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameBootstrapper : MonoBehaviour {

    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private SoundManager soundManager;
    [SerializeField] private CameraManager cameraManager;
    [Inline, SerializeField] private RaycastServiceConfig raycastConfig;
    [Inline, SerializeField] private CollisionServiceConfig collisionServiceConfig;
    [SerializeField] private KnnRunner knnRunner;
    [SerializeField] private FootstepSoundSystem footstepSoundSystem;
    
    private HealthSystem healthSystem;
    private FactionRegistry factionRegistry;
    private HitboxSystem hitboxSystem;
    private MotionSystem motionSystem;
    private VehicleSystem vehicleSystem;
    private MovementSystem movementSystem;
    private CombatSystem combatSystem;
    private PlayerController playerController;
    private EnemyController enemyController;
    private LevelController levelController;
    private RewardSpawnController rewardSpawnController;
    private RewardController rewardController;
    private DropSystem dropSystem;
    private AttachmentSystem attachmentSystem;
    private CarryingSystem carryingSystem;
    private ProjectileController projectileController;
    private RocketController rocketController;
    private WeaponController weaponController;
    private FormationController formationController;
    private RamSystem ramEffect;
    private InfantryController infantryController;
    private LoadoutController loadoutController;
    private ArmorController armorController;
    private PlatformController platformController;
    private TruckController truckController;
    private SpawnerController spawnerController;
    private ProductionBuildingController buildingController;
    private HeadquarterBuildingController headquarterBuildingController;

    private void Awake() {
        if (!NonNullValidator.ValidateScene()) {
            Debug.LogError("Game initialization aborted because the scene is invalid.", this);
            enabled = false;
        }
    }

    private IEnumerator Start() {
        Build();
        yield return Init();
    }

    private void Build() {
        var vehicleService = new VehicleService();
        var localAvoidanceService = new AvoidanceService();
        var pathfindingService = new PathfindingService(FlowFieldSystem.Instance);
        var physicsService = new RagdollService();
        var raycastService = new RaycastService(raycastConfig);
        var proximityService = new ProximityService(knnRunner);
        var collisionService = new CollisionService(collisionServiceConfig);
        var structureSystem = new StructureSystem(localAvoidanceService, collisionService);

        var weaponView = new WeaponView();
        var rewardView = new RewardView();
        var infantryView = new InfantryView();
        var infantryAudio = new InfantryAudio(footstepSoundSystem);
        var infantryPresenter = new InfantryPresenter(infantryView, infantryAudio);
        var rocketView = new RocketView(soundManager);
        var projectileView = new ProjectileView(soundManager);
        var productionBuildingView = new ProductionBuildingView();

        var entityMapping = new EntityMapping();
        var poseRegistry = new PoseRegistry();

        healthSystem = new HealthSystem();
        factionRegistry = new FactionRegistry();
        hitboxSystem = new HitboxSystem(factionRegistry, poseRegistry, raycastService, proximityService);
        vehicleSystem = new VehicleSystem(vehicleService, poseRegistry);
        motionSystem = new MotionSystem(physicsService, collisionService, healthSystem, poseRegistry);
        movementSystem = new MovementSystem(motionSystem, poseRegistry, localAvoidanceService);
        combatSystem = new CombatSystem(healthSystem, entityMapping, poseRegistry, motionSystem, hitboxSystem, movementSystem);

        rewardController = new RewardController(
            rewardView
        );

        dropSystem = new DropSystem(healthSystem, poseRegistry, rewardController);

        infantryController = new InfantryController(
            healthSystem,
            factionRegistry,
            infantryPresenter,
            dropSystem,
            motionSystem,
            movementSystem,
            combatSystem,
            hitboxSystem,
            entityMapping,
            poseRegistry
        );

        rocketController = new RocketController(
            rocketView,
            healthSystem,
            factionRegistry,
            hitboxSystem,
            motionSystem,
            entityMapping
        );

        projectileController = new ProjectileController(
            healthSystem,
            factionRegistry,
            projectileView,
            hitboxSystem,
            entityMapping,
            collisionService
        );

        weaponController = new WeaponController(
            weaponView,
            rocketController,
            projectileController,
            factionRegistry
        );

        attachmentSystem = new AttachmentSystem(poseRegistry, weaponController);

        // rocket controller used to be initialized before infantry controller

        formationController = new FormationController(
            infantryController
        );

        ramEffect = new RamSystem(
            healthSystem,
            factionRegistry,
            hitboxSystem,
            motionSystem,
            entityMapping,
            vehicleSystem
        );

        loadoutController = new LoadoutController(
            new LoadoutView(),
            weaponController,
            healthSystem,
            factionRegistry,
            hitboxSystem,
            entityMapping
        );

        carryingSystem = new CarryingSystem(poseRegistry, loadoutController);

        armorController = new ArmorController(
            healthSystem,
            factionRegistry,
            attachmentSystem,
            vehicleSystem,
            ramEffect,
            dropSystem,
            new ArmorPresenter(
                new ArmorAudio(soundManager),
                new ArmorView(),
                new ArmorUI(cameraManager)
            ),
            hitboxSystem,
            entityMapping,
            poseRegistry
        );

        var platformUI = new PlatformUI(cameraManager);
        platformController = new PlatformController(
            factionRegistry,
            carryingSystem,
            vehicleSystem,
            new PlatformPresenter(
                new PlatformView(),
                platformUI
            ),
            poseRegistry
        );

        var truckUI = new TruckUI(cameraManager);
        truckController = new TruckController(
            healthSystem,
            factionRegistry,
            ramEffect,
            new TruckPresenter(
                new TruckAudio(soundManager),
                new TruckView(),
                truckUI
            ),
            vehicleSystem,
            hitboxSystem,
            entityMapping,
            poseRegistry,
            attachmentSystem
        );

        var spawnService = new SpawnService(infantryController, armorController);

        spawnerController = new SpawnerController(
            spawnService
        );

        buildingController = new ProductionBuildingController(
            productionBuildingView,
            healthSystem,
            factionRegistry,
            structureSystem,
            spawnerController,
            hitboxSystem,
            entityMapping
        );

        headquarterBuildingController = new HeadquarterBuildingController(
            healthSystem,
            factionRegistry,
            structureSystem,
            hitboxSystem,
            entityMapping,
            new HeadquarterBuildingView(cameraManager)
        );

        var assemblingController = new AssemblingController(new AssemblingView(), 
            platformController, truckController, vehicleSystem);
        var aimingController = new AimingController(new AimingView(cameraManager), 
            weaponController, hitboxSystem, collisionService);
        var loaderController = new LoaderController(platformController, assemblingController);
        var selectingController = new SelectingController(new SelectingView(uiDocument), platformUI, 
            truckUI, assemblingController, platformController, truckController, aimingController);
        var drivingController = new DrivingController(truckController, vehicleSystem, platformController, assemblingController);
        playerController = new PlayerController(
            drivingController,
            assemblingController,
            loaderController,
            selectingController,
            aimingController,
            new CollectingController(rewardController, assemblingController, loaderController),
            new CameraController(new CameraView(cameraManager), assemblingController),
            new HintsController(new HintsView(uiDocument), aimingController, selectingController, drivingController)
        );

        rewardSpawnController = new RewardSpawnController(rewardController, playerController);

        enemyController = new EnemyController(
            new InfantryAIController(infantryController, pathfindingService, hitboxSystem, entityMapping, formationController),
            new ArmorAIController(healthSystem, pathfindingService, armorController, vehicleSystem, weaponController, hitboxSystem),
            new ProductionController(new ProducerFactory(buildingController, spawnerController), pathfindingService),
            new GoalsController(pathfindingService, platformController, truckController),
            new SquadsService(formationController, infantryController)
        );

        levelController = new LevelController(
            new LevelView(cameraManager, uiDocument),
            playerController,
            enemyController,
            headquarterBuildingController,
            rewardSpawnController
        );
    }

    private IEnumerator Init() {
        for (int i = 1; i < SceneManager.sceneCountInBuildSettings; i++) {
            if (!SceneManager.GetSceneByBuildIndex(i).isLoaded)
                yield return SceneManager.LoadSceneAsync(i, LoadSceneMode.Additive);
        }

        levelController.Init(GameObject.FindFirstObjectByType<LevelPrototypeSource>().Get());
    }

    private void Update() {
        healthSystem.Update();
        vehicleSystem.Update();
        attachmentSystem.Update();
        carryingSystem.Update();
        motionSystem.Update();
        movementSystem.Update();
        hitboxSystem.Update();
        dropSystem.Update();
        combatSystem.Update();

        ramEffect.Update();
        rewardController.Update();

        projectileController.Update();
        rocketController.Update();
        weaponController.Update();

        spawnerController.Update();
        loadoutController.Update();
        infantryController.Update();
        armorController.Update();
        platformController.Update();
        truckController.Update();

        formationController.Update();
        buildingController.Update();
        headquarterBuildingController.Update();

        enemyController.Update();
        playerController.Update();
        rewardSpawnController.Update();

        levelController.Update();
    }

    private void OnDestroy() {
        rewardController.Destroy();
    }

}
