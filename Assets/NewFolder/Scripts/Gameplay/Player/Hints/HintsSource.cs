using System;

using Codice.Client.BaseCommands.CheckIn.Progress;

using UnityEngine;

[Serializable]
public struct HintsSource {

    [SerializeField] private bool showHintsInDev;
    [Space]
    [SerializeField] private bool enableDrivingHint;
    [SerializeField] private DrivingInputDisplay displayPrefab;
    [SerializeField] private float drivingHintDisplayDuration;
    [Space]
    [SerializeField] private bool enableSelectionHint;
    [Space]
    [SerializeField] private bool enableFireHint;

    public HintsPrototype Get() {
        return new HintsPrototype {
            showHintsInDev = showHintsInDev,
            enableDrivingHint = enableDrivingHint,
            drivingDisplayPrefab = displayPrefab,
            drivingHintDisplayDuration = drivingHintDisplayDuration,
            enableSelectionHint = enableSelectionHint,
            enableFireHint = enableFireHint
        };
    }
}
