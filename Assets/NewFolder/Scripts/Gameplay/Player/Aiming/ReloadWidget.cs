using System.Collections.Generic;

using UnityEngine;

[ExecuteAlways]
public class ReloadWidget : MonoBehaviour {

    [SerializeField] private ReloadWidgetItem itemTemplate;
    [SerializeField] private float itemSpacing = 26f;
    [SerializeField] private Vector2 placementDirection = Vector2.right;
    [SerializeField] private Vector2 placementOffset = Vector3.zero;
    [SerializeField] private Sprite previewIcon;
    [SerializeField] private float[] previewProgress = { 0.8f, 0.55f, 0.25f };

    private readonly List<ReloadWidgetItem> entries = new ();
    private RectTransform canvasRect;
    private RectTransform previewRoot;
    private readonly List<ReloadWidgetItem> previewEntries = new ();
    private bool previewDirty = true;

    private void Awake() {
        canvasRect = (RectTransform)transform;
    }

    private void OnEnable() {
        previewDirty = true;
    }

    private void OnValidate() {
        previewDirty = true;
    }

    private void Update() {
        if (Application.isPlaying) {
            ClearPreview();
            return;
        }

        if (previewDirty)
            RefreshPreview();
        else
            UpdateLayout(previewEntries);
    }

    private void OnDisable() {
        ClearPreview();
    }

    public void SetStates(IReadOnlyList<ReloadWidgetState> states) {
        if (itemTemplate == null) {
            gameObject.SetActive(false);
            return;
        }

        if (canvasRect == null)
            canvasRect = (RectTransform)transform;

        while (entries.Count < states.Count)
            entries.Add(CreateEntry());
        while (entries.Count > states.Count) {
            Destroy(entries[entries.Count - 1].gameObject);
            entries.RemoveAt(entries.Count - 1);
        }

        for (var i = 0; i < states.Count; i++) {
            var state = states[i];
            var entry = entries[i];
            entry.SetState(state.category.bulletImage, state.progress);
            entry.gameObject.SetActive(true);
        }

        UpdateLayout(entries);
        gameObject.SetActive(states.Count > 0);
    }

    private ReloadWidgetItem CreateEntry() {
        if (itemTemplate == null)
            return null;
        var entry = Instantiate(itemTemplate, canvasRect, false);
        entry.name = itemTemplate.name;
        entry.gameObject.SetActive(false);
        return entry;
    }

    private void RefreshPreview() {
        ClearPreview();
        previewDirty = false;
        if (itemTemplate == null || canvasRect == null)
            return;

        var previewObject = new GameObject("Editor Preview", typeof(RectTransform));
        previewObject.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
        previewRoot = (RectTransform)previewObject.transform;
        previewRoot.SetParent(canvasRect, false);
        previewRoot.SetAsFirstSibling();

        var count = previewProgress == null ? 0 : previewProgress.Length;
        for (var i = 0; i < count; i++) {
            var item = Instantiate(itemTemplate, previewRoot, false);
            item.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
            item.name = $"Preview Item {i + 1}";
            item.SetState(previewIcon, previewProgress[i]);
            item.gameObject.SetActive(true);
            previewEntries.Add(item);
        }

        UpdateLayout(previewEntries);
    }

    private void UpdateLayout(IReadOnlyList<ReloadWidgetItem> items) {
        if (canvasRect == null || itemTemplate == null)
            return;

        var itemSize = ((RectTransform)itemTemplate.transform).sizeDelta;
        var transformedDirection = itemTemplate.GetDirectionInParentSpace(transform, placementDirection);
        var direction = new Vector2(transformedDirection.x, transformedDirection.y);
        direction = direction.sqrMagnitude > 0.0001f
            ? direction.normalized
            : Vector2.right;
        var itemStep = itemSize.x + itemSpacing;
        canvasRect.sizeDelta = new Vector2(
            itemSize.x + Mathf.Max(items.Count - 1, 0) * itemStep,
            itemSize.y);

        for (var i = 0; i < items.Count; i++) {
            var entryRect = (RectTransform)items[i].transform;
            entryRect.anchoredPosition = placementOffset + direction * i * itemStep;
        }
    }

    private void ClearPreview() {
        if (previewRoot == null)
            return;

        previewEntries.Clear();
        var previewObject = previewRoot.gameObject;
        previewRoot = null;
        if (Application.isPlaying)
            Destroy(previewObject);
        else
            DestroyImmediate(previewObject);
    }

}
