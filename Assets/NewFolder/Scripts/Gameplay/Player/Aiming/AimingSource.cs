using System;

using UnityEngine;

[Serializable]
public struct AimingSource {
    
    [SerializeField] private AimingDisplay displayPrefab;
    [SerializeField] private bool hideCursorWhenVisible;
    
    public AimingPrototype Get() {
        return new AimingPrototype {
            displayPrefab = displayPrefab,
            hideCursorWhenVisible = hideCursorWhenVisible
        };
    }
}
