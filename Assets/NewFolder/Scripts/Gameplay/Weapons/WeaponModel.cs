
using UnityEngine;

public class WeaponModel {
    
    public int Id { get; }
    public FactionId FactionId { get; }
    public WeaponConfig Config { get; }
    public WeaponCategory Category { get; }

    public WeaponModel(int id, FactionId factionId, WeaponConfig config, WeaponCategory category) {
        Id = id;
        FactionId = factionId;
        Config = config;
        Category = category;
    }

    public Vector3 Position { get; set; }
    public BallisticPrototype BallisticPrototype { get; set; }
    public Vector3 BallisticLaunchOffset { get; set; }
    public Vector3 AimPoint { get; set; }
    public float LastShootTime { get; set; }
    public bool FireRequested { get; set; }
    
}
