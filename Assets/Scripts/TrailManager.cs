using System.Collections.Generic;
using UnityEngine;

public class TrailManager : MonoBehaviour
{
    [SerializeField] private GameObject trailPrefab;
    private Trail playerTrail;

    private List<Vector3> playerTrailPoints = new();
    public List<Vector3> GetPlayerTrailList()
    {
        return playerTrailPoints;
    }

    void Start()
    {
        playerTrail = Instantiate(trailPrefab, transform).GetComponent<Trail>();
        playerTrail.tag = "PlayerTrail";
    }

    public void AddPlayerTrail(Vector3 position, Vector3 playerOffset)
    {
        playerTrailPoints.Add(position);
        playerTrail.AddPlayerTrail(position + playerOffset);
    }

    public int GetTrailPointIndex(Vector3 pointOnTrail)
    {
        Vector3 closestTrailPoint = new(999999f, 999999f, 999999f);
        for (int i = 0; i < playerTrailPoints.Count; i++)
        {
            if (Vector3.Distance(playerTrailPoints[i], pointOnTrail) < Vector3.Distance(closestTrailPoint, pointOnTrail))
                closestTrailPoint = playerTrailPoints[i];
        }
        return playerTrailPoints.IndexOf(closestTrailPoint);
    }
}
