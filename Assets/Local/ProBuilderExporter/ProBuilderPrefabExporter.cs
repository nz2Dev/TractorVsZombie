using UnityEngine;

/// <summary>
/// Stores the prefab asset that should be updated when this ProBuilder object is exported.
/// The export button is provided by the matching custom Inspector in the Editor folder.
/// </summary>
[DisallowMultipleComponent]
public sealed class ProBuilderPrefabExporter : MonoBehaviour
{
    [SerializeField, Tooltip("Prefab asset to update when exporting this ProBuilder object.")]
    private GameObject exportPrefab;

    public GameObject ExportPrefab => exportPrefab;
}
