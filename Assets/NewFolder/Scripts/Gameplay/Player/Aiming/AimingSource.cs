using System;

using UnityEngine;

[Serializable]
public struct AimingSource {
    
    [SerializeField] private GameObject aimVisualsPrefab;
    [SerializeField] private bool hideCursorWhenVisible;
    
    public AimingPrototype Get() {
        return new AimingPrototype {
            aimVisualsPrefab = aimVisualsPrefab,
            hideCursorWhenVisible = hideCursorWhenVisible
        };
    }
}
