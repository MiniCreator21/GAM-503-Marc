using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 1f;
    public float health = 1f;
    private bool playerDied = false;
    [SerializeField] private UIManager uIManager;

    void Start()
    {
        InitialiseHealth();
    }
    private void InitialiseHealth()
    {
        health = maxHealth;
    }

    void Update()
    {
        CheckForDeath();
    }
    private void CheckForDeath()
    {
        if (GameData.GameWon) return;
        if (health <= 0)
        {
            if (!playerDied)
            {
                playerDied = true;
                PlayerDeath();
            }
        }
    }

    private void PlayerDeath()
    {
        Debug.Log("Player died");
        uIManager.ShowLose();
        Destroy(gameObject);
    }

    public void Damage(float damageAmount)
    {
        if (GameData.GameWon) return;
        health -= damageAmount;
        Debug.Log("Player damaged for " + damageAmount);
    }
}
