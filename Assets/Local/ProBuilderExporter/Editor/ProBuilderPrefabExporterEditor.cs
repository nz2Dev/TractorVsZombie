using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.ProBuilder;

[CustomEditor(typeof(ProBuilderPrefabExporter))]
public sealed class ProBuilderPrefabExporterEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        var exporter = (ProBuilderPrefabExporter)target;
        var canExport = !EditorApplication.isPlaying;

        using (new EditorGUI.DisabledScope(!canExport))
        {
            if (GUILayout.Button("Export to Assigned Prefab"))
                Export(exporter);
        }

        if (EditorApplication.isPlaying)
            EditorGUILayout.HelpBox("Stop Play mode before exporting prefab assets.", MessageType.Info);
    }

    private static void Export(ProBuilderPrefabExporter exporter)
    {
        var source = exporter.gameObject;
        var targetPrefab = exporter.ExportPrefab;
        var prefabPath = targetPrefab != null ? AssetDatabase.GetAssetPath(targetPrefab) : null;

        if (targetPrefab == null)
        {
            prefabPath = EditorUtility.SaveFilePanelInProject(
                "Choose Export Prefab Location",
                source.name,
                "prefab",
                "Choose where to create the exported prefab.");

            if (string.IsNullOrEmpty(prefabPath))
                return;
        }

        if (string.IsNullOrEmpty(prefabPath) ||
            (targetPrefab != null && !PrefabUtility.IsPartOfPrefabAsset(targetPrefab)))
        {
            EditorUtility.DisplayDialog("Export ProBuilder Prefab", "Assign a prefab asset from the Project window.", "OK");
            return;
        }

        if (targetPrefab != null && PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(source) == prefabPath)
        {
            EditorUtility.DisplayDialog("Export ProBuilder Prefab", "The export target cannot be the source prefab.", "OK");
            return;
        }

        var sourceMeshes = source.GetComponentsInChildren<ProBuilderMesh>(true);
        if (sourceMeshes.Length == 0)
        {
            EditorUtility.DisplayDialog("Export ProBuilder Prefab", "No ProBuilder meshes were found on this object or its children.", "OK");
            return;
        }

        GameObject exportRoot = null;
        var transientMeshes = new List<Mesh>();
        var sourceMeshReferences = GetSourceMeshReferences(sourceMeshes);

        try
        {
            exportRoot = Instantiate(source);
            exportRoot.name = source.name;

            // Export a standalone prefab even when the source object is a prefab instance.
            var prefabInstanceRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(exportRoot);
            if (prefabInstanceRoot != null)
                PrefabUtility.UnpackPrefabInstance(prefabInstanceRoot, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

            var exportedMeshes = exportRoot.GetComponentsInChildren<ProBuilderMesh>(true);
            MakeProBuilderMeshesIndependent(exportedMeshes, sourceMeshReferences, transientMeshes);

            foreach (var proBuilderMesh in exportedMeshes)
            {
                proBuilderMesh.ToMesh();
                proBuilderMesh.Refresh();
                UnityEditor.ProBuilder.EditorMeshUtility.Optimize(proBuilderMesh);

                var meshFilter = proBuilderMesh.GetComponent<MeshFilter>();
                if (meshFilter == null)
                    meshFilter = proBuilderMesh.gameObject.AddComponent<MeshFilter>();

                var hierarchyPath = GetHierarchyPath(exportRoot.transform, proBuilderMesh.transform);
                var meshAsset = SaveMeshAsset(
                    meshFilter.sharedMesh,
                    prefabPath,
                    hierarchyPath);

                SetProBuilderMeshReference(proBuilderMesh, meshAsset);
                meshFilter.sharedMesh = meshAsset;

                var meshCollider = proBuilderMesh.GetComponent<MeshCollider>();
                if (meshCollider != null)
                    meshCollider.sharedMesh = meshAsset;
            }

            StripProBuilderComponents(exportRoot);

            PrefabUtility.SaveAsPrefabAsset(exportRoot, prefabPath, out var saveSucceeded);
            if (!saveSucceeded)
                throw new InvalidOperationException($"Unity could not save the exported prefab at '{prefabPath}'.");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            var exportedPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (exporter.ExportPrefab == null && exportedPrefab != null)
            {
                var serializedExporter = new SerializedObject(exporter);
                serializedExporter.FindProperty("exportPrefab").objectReferenceValue = exportedPrefab;
                serializedExporter.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(exporter);
                PrefabUtility.RecordPrefabInstancePropertyModifications(exporter);
                if (exporter.gameObject.scene.IsValid())
                    EditorSceneManager.MarkSceneDirty(exporter.gameObject.scene);
            }

            EditorGUIUtility.PingObject(exportedPrefab);
            Debug.Log($"Exported '{source.name}' to '{prefabPath}'.", source);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception, source);
            EditorUtility.DisplayDialog("Export ProBuilder Prefab", "Export failed. See the Console for details.", "OK");
        }
        finally
        {
            if (exportRoot != null)
                DestroyImmediate(exportRoot);

            foreach (var transientMesh in transientMeshes)
            {
                if (transientMesh != null && !EditorUtility.IsPersistent(transientMesh))
                    DestroyImmediate(transientMesh);
            }
        }
    }

    private static HashSet<Mesh> GetSourceMeshReferences(IEnumerable<ProBuilderMesh> meshes)
    {
        var references = new HashSet<Mesh>();
        foreach (var proBuilderMesh in meshes)
        {
            var meshFilter = proBuilderMesh.GetComponent<MeshFilter>();
            if (meshFilter != null && meshFilter.sharedMesh != null)
                references.Add(meshFilter.sharedMesh);

            var serializedMesh = new SerializedObject(proBuilderMesh).FindProperty("m_Mesh");
            if (serializedMesh?.objectReferenceValue is Mesh internalMesh)
                references.Add(internalMesh);
        }

        return references;
    }

    private static void MakeProBuilderMeshesIndependent(
        IEnumerable<ProBuilderMesh> meshes,
        ISet<Mesh> sourceMeshReferences,
        ICollection<Mesh> transientMeshes)
    {
        foreach (var proBuilderMesh in meshes)
        {
            // Destroying an exported ProBuilder component must not destroy a mesh still used by the source.
            proBuilderMesh.preserveMeshAssetOnDestroy = true;

            var meshFilter = proBuilderMesh.GetComponent<MeshFilter>();
            // ProBuilder stores its mesh in a serialized internal field as well as MeshFilter.sharedMesh.
            var serializedMesh = new SerializedObject(proBuilderMesh);
            var meshProperty = serializedMesh.FindProperty("m_Mesh");
            if (meshProperty == null)
                throw new InvalidOperationException($"Could not isolate ProBuilder mesh '{proBuilderMesh.name}'.");

            var currentMesh = meshProperty.objectReferenceValue as Mesh;
            if (currentMesh == null && meshFilter != null)
                currentMesh = meshFilter.sharedMesh;
            if (currentMesh == null)
                continue;

            // Awake may have generated a temporary mesh on the clone before it was detached.
            if (!EditorUtility.IsPersistent(currentMesh) && !sourceMeshReferences.Contains(currentMesh))
                transientMeshes.Add(currentMesh);

            var meshCopy = Instantiate(currentMesh);
            transientMeshes.Add(meshCopy);
            meshCopy.name = currentMesh.name;

            meshProperty.objectReferenceValue = meshCopy;
            serializedMesh.ApplyModifiedPropertiesWithoutUndo();

            if (meshFilter == null)
                meshFilter = proBuilderMesh.gameObject.AddComponent<MeshFilter>();
            meshFilter.sharedMesh = meshCopy;
        }
    }

    private static void SetProBuilderMeshReference(ProBuilderMesh proBuilderMesh, Mesh mesh)
    {
        var serializedMesh = new SerializedObject(proBuilderMesh);
        var meshProperty = serializedMesh.FindProperty("m_Mesh");
        if (meshProperty == null)
            throw new InvalidOperationException($"Could not assign the exported mesh to '{proBuilderMesh.name}'.");

        meshProperty.objectReferenceValue = mesh;
        serializedMesh.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Mesh SaveMeshAsset(Mesh sourceMesh, string prefabPath, string hierarchyPath)
    {
        if (sourceMesh == null)
            throw new InvalidOperationException($"ProBuilder did not generate a mesh for '{hierarchyPath}'.");

        var prefabDirectory = Path.GetDirectoryName(prefabPath)?.Replace('\\', '/');
        var prefabName = Path.GetFileNameWithoutExtension(prefabPath);
        var meshFileName = string.IsNullOrEmpty(hierarchyPath)
            ? prefabName
            : $"{prefabName}_{MakeSafeFileName(hierarchyPath)}_{Hash128.Compute(hierarchyPath)}";
        var meshPath = $"{prefabDirectory}/{meshFileName}.asset";

        var existingMesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
        var generatedMesh = Instantiate(sourceMesh);
        generatedMesh.name = prefabName;

        if (existingMesh != null)
        {
            // Replacing the asset file preserves its GUID while updating the native Mesh data.
            var temporaryPath = AssetDatabase.GenerateUniqueAssetPath(meshPath);
            try
            {
                AssetDatabase.CreateAsset(generatedMesh, temporaryPath);
                FileUtil.ReplaceFile(temporaryPath, meshPath);
            }
            catch
            {
                if (generatedMesh != null && !EditorUtility.IsPersistent(generatedMesh))
                    DestroyImmediate(generatedMesh);
                throw;
            }
            finally
            {
                if (AssetDatabase.LoadMainAssetAtPath(temporaryPath) != null)
                    AssetDatabase.DeleteAsset(temporaryPath);
            }

            AssetDatabase.ImportAsset(meshPath, ImportAssetOptions.ForceUpdate);
            var updatedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if (updatedMesh == null)
                throw new InvalidOperationException($"Unity could not reload the updated mesh asset at '{meshPath}'.");
            return updatedMesh;
        }

        try
        {
            AssetDatabase.CreateAsset(generatedMesh, meshPath);
        }
        catch
        {
            if (generatedMesh != null && !EditorUtility.IsPersistent(generatedMesh))
                DestroyImmediate(generatedMesh);
            throw;
        }
        return generatedMesh;
    }

    private static string MakeSafeFileName(string value)
    {
        return string.Concat(value.Select(character =>
            char.IsLetterOrDigit(character) || character == '_' || character == '-' ? character : '_'));
    }

    private static void StripProBuilderComponents(GameObject root)
    {
        var proBuilderAssembly = typeof(ProBuilderMesh).Assembly;
        foreach (var component in root.GetComponentsInChildren<Component>(true))
        {
            if (component != null && component.GetType().Assembly == proBuilderAssembly)
                DestroyImmediate(component);
        }

        foreach (var authoringComponent in root.GetComponentsInChildren<ProBuilderPrefabExporter>(true))
            DestroyImmediate(authoringComponent);
    }

    private static string GetHierarchyPath(Transform root, Transform child)
    {
        var parts = new Stack<string>();
        for (var current = child; current != null; current = current.parent)
        {
            if (current == root)
                break;

            parts.Push($"{current.name}[{current.GetSiblingIndex()}]");
        }

        return string.Join("/", parts);
    }
}
