using UnityEngine;

public class TrailManager : MonoBehaviour
{
    #region Variables 
    [SerializeField] private GameObject trailPrefab;
    private Trail playerTrail;
    private int playerTrailNumber = 0;
    #endregion

    #region Start
    void Start()
    {
        Initialise();
    }

    public void Initialise()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
        playerTrailNumber = 0;
        StartNewPlayerTrail();
    }
    #endregion

    #region Public functions 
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
    #endregion
}
