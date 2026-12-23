using System;
using System.Collections.Generic;

using Unity.Mathematics;

using UnityEngine;
using UnityEngine.Assertions;

[RequireComponent(typeof(BoxCollider))]
public class ORCABoxObstacleVertices : ORCAObstacleVertices {
    
    [HideInInspector, SerializeField] private BoxCollider boxCollider;
    
    private float3[] localVertices;
    
    public override bool InverseORCAOrder => true;

#if UNITY_EDITOR
    private void OnValidate() {
        boxCollider = GetComponent<BoxCollider>();
        if (boxCollider != null)
            ComputeLocalVertices();
    }
#endif

    private void Awake() {
        Assert.IsNotNull(boxCollider);
        ComputeLocalVertices();
    }

    public override void ReadWorldVertices(List<float3> verticesBuffer) {
        if (localVertices == null)
            ComputeLocalVertices();

        verticesBuffer.Clear();
        for (int i = 0; i < localVertices.Length; i++)
            verticesBuffer.Add(transform.TransformPoint(localVertices[i]));
    }

    private void ComputeLocalVertices() {
        if (boxCollider == null)
            boxCollider = GetComponent<BoxCollider>();

        localVertices = new float3[4];
        ComputeBoxVerticies(boxCollider.size * 0.5f, boxCollider.center);
    }

    private void ComputeBoxVerticies(Vector3 halfSize, Vector3 center) {
        var left = center.x - halfSize.x;
        var right = center.x + halfSize.x;
        var forward = center.z + halfSize.z;
        var backward = center.z - halfSize.z;
        localVertices[0] = new float3(left, 0, backward);
        localVertices[1] = new float3(left, 0, forward);
        localVertices[2] = new float3(right, 0, forward);
        localVertices[3] = new float3(right, 0, backward);
    }

}
