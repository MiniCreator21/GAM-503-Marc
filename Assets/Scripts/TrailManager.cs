using System.Collections.Generic;
using UnityEngine;

public class TrailManager : MonoBehaviour
{
    private List<Transform> playerTrailList = new();
    public List<Transform> GetPlayerTrailList()
    {
        return playerTrailList;
    }

    public void AddPlayerTrail(Transform playerTrail)
    {
        playerTrail.SetParent(transform);
        playerTrailList.Add(playerTrail);
    }

    public int GetTrailPointIndex(Transform trailPoint)
    {
        return playerTrailList.IndexOf(trailPoint);
    }
}
