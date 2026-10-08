using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class TrailManager : MonoBehaviour
{
    private LineRenderer lr;

    private List<Transform> playerTrailList = new();
    public List<Transform> GetPlayerTrailList()
    {
        return playerTrailList;
    }

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
    }

    void Start()
    {
        lr.positionCount = 0;
    }

    public void AddPlayerTrail(Transform playerTrail)
    {
        playerTrail.SetParent(transform);
        playerTrailList.Add(playerTrail);
        lr.positionCount = playerTrailList.Count;
        lr.SetPosition(playerTrailList.Count - 1, playerTrail.position);
    }

    public int GetTrailPointIndex(Transform trailPoint)
    {
        return playerTrailList.IndexOf(trailPoint);
    }
}
