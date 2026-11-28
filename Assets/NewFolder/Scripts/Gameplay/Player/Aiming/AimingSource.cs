using System;

using UnityEngine;

[Serializable]
public struct AimingSource {
    
    [SerializeField] private GameObject aimVisualsPrefab;
    [SerializeField] private ReloadWidget reloadWidgetPrefab;
    [SerializeField] private bool hideCursorWhenVisible;
    
    public AimingPrototype Get() {
        return new AimingPrototype {
            aimVisualsPrefab = aimVisualsPrefab,
            reloadWidgetPrefab = reloadWidgetPrefab,
            hideCursorWhenVisible = hideCursorWhenVisible
        };
    }
}
