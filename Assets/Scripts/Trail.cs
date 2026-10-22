using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Trail : MonoBehaviour
{
    private LineRenderer lr;

    private List<Vector3> trailPointList = new();

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
    }

    void Start()
    {
        tag = "PlayerTrail";
        lr.positionCount = 0;
    }

    public void AddPlayerTrail(Vector3 position)
    {
        trailPointList.Add(position);
        lr.positionCount = trailPointList.Count;
        lr.SetPosition(trailPointList.Count - 1, position);
        GenerateMeshCollider();
    }

    private void GenerateMeshCollider()
    {
        if (!TryGetComponent<MeshCollider>(out var collider)) collider = gameObject.AddComponent<MeshCollider>();

        Mesh mesh = new();
        lr.BakeMesh(mesh);
        collider.sharedMesh = mesh;
    }
}
