using UnityEngine;

public struct WeaponState {
    public Vector3 position;
    public AimConfig aimConfig;
    public Vector3 aimPoint;
    public WeaponCategory category;
    public float cooldownRemaining;
    public float cooldownDuration;
}
