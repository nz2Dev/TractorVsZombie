using System;

using UnityEngine;

[Serializable]
public struct AimingSource {
    
    [SerializeField] private GameObject aimVisualsPrefab;
    [SerializeField] private ReloadDisplay reloadDisplayPrefab;
    [SerializeField] private bool hideCursorWhenVisible;
    
    public AimingPrototype Get() {
        return new AimingPrototype {
            aimVisualsPrefab = aimVisualsPrefab,
            reloadDisplayPrefab = reloadDisplayPrefab,
            hideCursorWhenVisible = hideCursorWhenVisible
        };
    }
}
