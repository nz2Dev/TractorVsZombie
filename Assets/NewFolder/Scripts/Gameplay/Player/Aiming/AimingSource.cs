using System;

using UnityEngine;

[Serializable]
public struct AimingSource {
    
    [SerializeField] private GameObject aimVisualsPrefab;
    
    public AimingPrototype Get() {
        return new AimingPrototype {
            aimVisualsPrefab = aimVisualsPrefab
        };
    }
}