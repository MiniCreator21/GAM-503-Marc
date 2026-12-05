using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerHealth))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerStamina))]
[RequireComponent(typeof(PlayerInventory))]
public class PlayerManager : MonoBehaviour
{
    #region Health
    [Header("Health")]
    [SerializeField] private float maxHealth = 1f;
    #endregion

    #region Movement
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float jumpTime = 1f;
    #endregion

    #region Stamina
    [Header("Stamina")]
    [SerializeField] private float staminaForJump = 4f;
    [SerializeField] private float maxStamina = 10f;
    [SerializeField] private float staminaRegenerationRate = 0.5f;
    [SerializeField] private float staminaRegenWaitTime = 2f;
    #endregion

    #region Trail 
    [Header("Trail")]
    [SerializeField] private float trailDropInterval = 0.1f;
    #endregion 

    #region Inventory
    [Header("Inventory")]
    [SerializeField] private List<int> pelletsRequiredPerLevel;
    #endregion

    #region Dependencies 
    [Header("Dependencies")]
    public UIManager uIManager;
    private PlayerHealth playerHealth;
    private PlayerMovement playerMovement;
    private PlayerStamina playerStamina;
    private PlayerInventory playerInventory;
    #endregion

    #region Start 
    void Start()
    {
        Initialise();
    }
    
    public void Initialise()
    {
        InitialiseHealth();
        InitialiseMovement();
        InitialiseStamina();
        InitialiseInventory();
    }
    private void InitialiseHealth()
    {
        playerHealth = GetComponent<PlayerHealth>();
        playerHealth.InitialiseHealth(maxHealth);
    }
    private void InitialiseMovement()
    {
        playerMovement = GetComponent<PlayerMovement>();
        playerMovement.InitialiseMovement(moveSpeed, jumpForce, jumpTime, staminaForJump, trailDropInterval);
    }
    private void InitialiseStamina()
    {
        playerStamina = GetComponent<PlayerStamina>();
        playerStamina.InitialiseStamina(maxStamina, staminaRegenerationRate, staminaRegenWaitTime);
    }
    private void InitialiseInventory()
    {
        playerInventory = GetComponent<PlayerInventory>();
        playerInventory.InitialiseInventory(pelletsRequiredPerLevel);
    }
    #endregion

    #region Win/Lose Game 
    public void LoseGame()
    {
        uIManager.ShowLose();
    }
    public void WinGame()
    {
        uIManager.ShowWin();
        GameData.GameWon = true;
    }
    #endregion
}
