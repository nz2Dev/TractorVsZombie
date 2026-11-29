using System.Collections.Generic;

using UnityEngine;

public struct ReloadWidgetState {
    public readonly Sprite icon;
    public readonly float progress;

    public ReloadWidgetState(Sprite icon, float progress) {
        this.icon = icon;
        this.progress = progress;
    }
}

public class AimingDisplay : MonoBehaviour {

    [SerializeField] private GameObject aimVisuals;
    [SerializeField] private ReloadWidgetItem itemTemplate;
    [SerializeField] private Transform layoutContainer;

    private readonly List<ReloadWidgetItem> entries = new();

    private void Awake() {
        for (int i = 0; i < layoutContainer.childCount; i++) {
            Destroy(layoutContainer.GetChild(i).gameObject);
        }
    }

    public void SetReloadStates(IReadOnlyList<ReloadWidgetState> states) {
        while (entries.Count < states.Count) {
            entries.Add(CreateEntry());
        }
        while (entries.Count > states.Count) {
            Destroy(entries[entries.Count - 1].gameObject);
            entries.RemoveAt(entries.Count - 1);
        }

        for (var i = 0; i < states.Count; i++) {
            var state = states[i];
            var entry = entries[i];
            entry.SetState(state.icon, state.progress);
            entry.gameObject.SetActive(true);
        }
    }

    private ReloadWidgetItem CreateEntry() {
        var entry = Instantiate(itemTemplate, layoutContainer, false);
        entry.name = itemTemplate.name;
        entry.gameObject.SetActive(false);
        return entry;
    }

}
