using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

static class EmbedProBuilder
{
    static EmbedRequest request;
    static double startTime, nextLog;

    [MenuItem("Tools/Embed ProBuilder")]
    static void Embed()
    {
        if (request != null && !request.IsCompleted)
        {
            Debug.LogWarning("[Embed] Already running.");
            return;
        }

        Debug.Log("[Embed] Starting to embed com.unity.probuilder...");
        startTime = EditorApplication.timeSinceStartup;
        nextLog = startTime + 2;
        request = Client.Embed("com.unity.probuilder");
        EditorApplication.update += Progress;
    }

    static void Progress()
    {
        double now = EditorApplication.timeSinceStartup;

        if (!request.IsCompleted)
        {
            if (now >= nextLog)
            {
                Debug.Log($"[Embed] Still working... {now - startTime:F0}s");
                nextLog = now + 2;
            }
            return;
        }

        EditorApplication.update -= Progress;

        if (request.Status == StatusCode.Success)
            Debug.Log($"[Embed] Done: {request.Result.packageId} at {request.Result.resolvedPath}");
        else
            Debug.LogError($"[Embed] Failed: {request.Error?.message}");
    }
}