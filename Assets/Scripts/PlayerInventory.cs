using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerManager))]
public class PlayerInventory : MonoBehaviour
{
    #region Variables 
    private List<int> pelletsRequiredPerLevel;
    public int pelletsCollected = 0;
    private PlayerManager playerManager;
    #endregion

    #region Start 
    void Start()
    {
        playerManager = GetComponent<PlayerManager>();
    }

    public void InitialiseInventory(List<int> pelletsRequiredPerLevelInput)
    {
        pelletsRequiredPerLevel = pelletsRequiredPerLevelInput;
        pelletsCollected = 0;
    }
    #endregion

    #region Win Check 
    private void CheckForItemRequirements()
    {
        if (pelletsCollected >= pelletsRequiredPerLevel[GameData.Level - 1])
        {
            playerManager.WinGame();
        }
    }
    #endregion

    #region Pellet Collection 
    public void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Pellet"))
        {
            pelletsCollected += 1;
            Destroy(collision.gameObject);
            CheckForItemRequirements();
        }
    }
    #endregion
}
