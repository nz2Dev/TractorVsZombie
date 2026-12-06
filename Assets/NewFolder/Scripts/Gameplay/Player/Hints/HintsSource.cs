using System;
using UnityEngine;

[Serializable]
public struct HintsSource {

    [SerializeField] private DrivingInputDisplay displayPrefab;
    [SerializeField] private float drivingHintDisplayDuration;

    public HintsPrototype Get() {
        return new HintsPrototype {
            drivingDisplayPrefab = displayPrefab,
            drivingHintDisplayDuration = drivingHintDisplayDuration,
        };
    }
}
