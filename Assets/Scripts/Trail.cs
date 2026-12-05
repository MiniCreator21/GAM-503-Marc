using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Trail : MonoBehaviour
{
    #region Variables 
    private LineRenderer lr;

    private List<Vector3> trailPointList = new();
    public List<Vector3> GetTrailList()
    {
        return trailPointList;
    }
    #endregion 

    #region Awake 
    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.positionCount = 0;
        tag = "PlayerTrail";
    }
    #endregion 

    #region Public functions 
    public int GetTrailPointIndex(Vector3 pointOnTrail)
    {
        Vector3 closestTrailPoint = new(999999f, 999999f, 999999f);
        for (int i = 0; i < trailPointList.Count; i++)
        {
            if (Vector3.Distance(trailPointList[i], pointOnTrail) < Vector3.Distance(closestTrailPoint, pointOnTrail))
                closestTrailPoint = trailPointList[i];
        }
        return trailPointList.IndexOf(closestTrailPoint);
    }

    public void AddPlayerTrail(Vector3 position)
    {
        trailPointList.Add(position);
        lr.positionCount = trailPointList.Count;
        lr.SetPosition(trailPointList.Count - 1, position);
        GenerateMeshCollider();
    }
    #endregion

    #region Mesh Collider 
    private void GenerateMeshCollider()
    {
        if (!TryGetComponent<MeshCollider>(out var collider)) collider = gameObject.AddComponent<MeshCollider>();

        Mesh mesh = new();
        lr.BakeMesh(mesh);
        collider.sharedMesh = mesh;
    }
    #endregion
}
