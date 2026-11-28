using System.Collections.Generic;


using UnityEngine;

public class WeaponController {
    
    private readonly WeaponView view;
    private readonly RocketController rocketController;
    private readonly ProjectileController projectileController;
    private readonly FactionRegistry factionRegistry;

    private int idCounter;
    private readonly Dictionary<int, WeaponModel> registry = new ();

    public WeaponController(WeaponView view, RocketController rocketController, ProjectileController projectileController, FactionRegistry factionRegistry) {
        this.view = view;
        this.rocketController = rocketController;
        this.projectileController = projectileController;
        this.factionRegistry = factionRegistry;
    }

    public void Update() {
        UpdateFire();
    }

    // TODO: make consistent Creation
    // prototypes can have its default postion/rotation
    // but each call should supplement position/rotation overrides
    public int SpawnWeapon(FactionId ownerFactionId, WeaponPrototype prototype) {
        var nextId = ++idCounter;
        var model = new WeaponModel(nextId, ownerFactionId, prototype.config, prototype.category);
        registry[nextId] = model;

        model.Position = prototype.position;
        model.BallisticPrototype = prototype.ballisticPrototype;
        model.BallisticLaunchOffset = prototype.ballisticLaunchOffset;
        model.LastShootTime = Time.time;

        var faction = factionRegistry.ReadState(ownerFactionId);
        view.AddWeapon(model.Id, prototype.position, prototype.visualsPrefab, faction.alie);
        return model.Id;
    }

    public WeaponState ReadWeaponState(int weaponId) {
        var weapon = registry[weaponId];
        return new WeaponState {
            position = weapon.Position,
            aimConfig = weapon.Config.aimConfig,
            aimPoint = weapon.AimPoint,
            category = weapon.Category,
            cooldownDuration = weapon.Config.cooldownSec,
            cooldownRemaining = Mathf.Clamp(weapon.LastShootTime + weapon.Config.cooldownSec - Time.time, 0f, weapon.Config.cooldownSec)
        };
    }

    public FactionState ReadWeaponFaction(int weaponId) {
        return factionRegistry.ReadState(registry[weaponId].FactionId);
    }

    public void AimWeapon(int weaponId, Vector3 target) {
        var weapon = registry[weaponId];
        var aimInput = new AimInput { deltaTime = Time.deltaTime, position = weapon.Position, previousAim = weapon.AimPoint, targetAim = target };
        weapon.AimPoint = AimStrategy.Evaluate(weapon.Config.aimConfig, aimInput);
        view.UpdateAim(weapon.Id, weapon.AimPoint, weapon.BallisticPrototype);
    }

    public void Fire(int weaponId) {
        registry[weaponId].FireRequested = true;
    }

    public void MoveWeapon(int weaponId, Vector3 position) {
        var weapon = registry[weaponId];
        weapon.Position = position;
        view.UpdatePosition(weaponId, weapon.Position);
    }

    public void DeleteWeapon(int weaponId) {
        view.RemoveWeapon(weaponId);
        registry.Remove(weaponId);
    }

    private void UpdateFire() {
        foreach (var model in registry.Values) {
            if (!model.FireRequested) {
                continue;
            }

            model.FireRequested = false;
            if (model.LastShootTime + model.Config.cooldownSec < Time.time) {
                model.LastShootTime = Time.time;
                FireBallistic(model);
                view.ShowActivation(model.Id, model.BallisticPrototype);
            }
        }
    }

    private void FireBallistic(WeaponModel weapon) {
        switch (weapon.BallisticPrototype.type) {
            case BallisticType.Bullet:
                FireBullet(weapon);
                break;
            case BallisticType.Rocket:
                FireRocket(weapon);
                break;
        }
    }

    private void FireBullet(WeaponModel weapon) {
        var launchPoint = weapon.Position + weapon.BallisticLaunchOffset;
        var projectileDirection = (weapon.AimPoint - launchPoint).normalized;
        projectileController.Create(
            weapon.FactionId,
            weapon.BallisticPrototype.projectilePrototype,
            new Orientation { 
                origin = launchPoint, 
                direction = projectileDirection
            }
        );
    }

    private void FireRocket(WeaponModel weapon) {
        rocketController.Create(
            weapon.FactionId,
            weapon.BallisticPrototype.rocketPrototype,
            new FlyPath {
                launchPoint = weapon.Position + weapon.BallisticLaunchOffset,
                landPoint = weapon.AimPoint,
            }
        );
    }

}
