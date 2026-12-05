using UnityEngine;

[RequireComponent(typeof(PlayerManager))]
public class PlayerHealth : MonoBehaviour
{
    #region Variables
    private float maxHealth;
    public float health = 1f;
    public bool playerDied = false;
    private PlayerManager playerManager;
    #endregion

    #region Start 
    void Start()
    {
        playerManager = GetComponent<PlayerManager>();
    }

    public void InitialiseHealth(float maxHealthAmount)
    {
        maxHealth = maxHealthAmount;
        health = maxHealth;
    }
    #endregion

    #region Update 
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
    #endregion

    #region Player Death 
    private void PlayerDeath()
    {
        playerManager.LoseGame();
        Destroy(gameObject);
    }
    #endregion

    #region Damage function 
    public void Damage(float damageAmount)
    {
        if (GameData.GameWon) return;
        health -= damageAmount;
        //Debug.Log("Player damaged for " + damageAmount);
    }
    #endregion
}
