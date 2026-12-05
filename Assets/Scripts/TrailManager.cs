using UnityEngine;

public class TrailManager : MonoBehaviour
{
    [SerializeField] private GameObject trailPrefab;
    private Trail playerTrail;
    private int playerTrailNumber = 0;

    public void StartNewPlayerTrail()
    {
        playerTrail = Instantiate(trailPrefab, transform).GetComponent<Trail>();
        playerTrail.tag = "PlayerTrail";
        playerTrailNumber += 1;
        playerTrail.name = "PlayerTrail" + playerTrailNumber;
    }

    public void AddPlayerTrail(Vector3 position, Vector3 playerOffset)
    {
        playerTrail.AddPlayerTrail(position + playerOffset);
    }
}
