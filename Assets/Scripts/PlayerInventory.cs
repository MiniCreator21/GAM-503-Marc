using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private UIManager uIManager;
    [SerializeField] private List<int> pelletsRequiredPerLevel;
    private int pelletsCollected = 0;

    void Start()
    {
        InitialiseInventory();
    }
    private void InitialiseInventory()
    {
        pelletsCollected = 0;
    }

    private void WinGame()
    {
        uIManager.ShowWin();
        GameData.GameWon = true;
    }

    private void CheckForItemRequirements()
    {
        if (pelletsCollected >= pelletsRequiredPerLevel[GameData.Level - 1])
        {
            WinGame();
        }
    }

    public void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Pellet"))
        {
            pelletsCollected += 1;
            Destroy(collision.gameObject);
            CheckForItemRequirements();
        }
    }
}
