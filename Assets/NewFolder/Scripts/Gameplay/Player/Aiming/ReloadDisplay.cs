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

public class ReloadDisplay : MonoBehaviour {

    [SerializeField] private ReloadWidgetItem itemTemplate;
    [SerializeField] private Transform layoutContainer;

    private readonly List<ReloadWidgetItem> entries = new();

    public void SetStates(IReadOnlyList<ReloadWidgetState> states) {
        if (itemTemplate == null || layoutContainer == null) {
            gameObject.SetActive(false);
            return;
        }

        while (entries.Count < states.Count)
            entries.Add(CreateEntry());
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

        gameObject.SetActive(states.Count > 0);
    }

    private ReloadWidgetItem CreateEntry() {
        var entry = Instantiate(itemTemplate, layoutContainer, false);
        entry.name = itemTemplate.name;
        entry.gameObject.SetActive(false);
        return entry;
    }

}
