using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private UIManager uIManager;
    [SerializeField] private List<string> collectableItems;
    private int[] inventory;

    void Start()
    {
        InitialiseInventory();
    }
    private void InitialiseInventory()
    {
        inventory = new int[collectableItems.Count];
    }

    public void OnTriggerEnter(Collider collision)
    {
        for (int i = 0; i < collectableItems.Count; i++)
        {
            if (collision.CompareTag(collectableItems[i]))
            {
                inventory[i] += 1;
                Debug.Log(inventory[i] + " " + collectableItems[i] + " in inventory");
                Destroy(collision.gameObject);
            }
        }
    }
}
