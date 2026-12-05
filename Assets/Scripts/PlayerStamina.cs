using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerManager))]
public class PlayerStamina : MonoBehaviour
{
    #region Variables 
    private float maxStamina = 10f;
    public float stamina = 10f;
    private float staminaRegenerationRate = 0.5f;
    private float staminaRegenWaitTime = 2f;
    public bool staminaRegenerating = false;
    private PlayerManager playerManager;
    private UIManager uIManager;
    #endregion

    #region Start 
    void Start()
    {
        playerManager = GetComponent<PlayerManager>();
        uIManager = playerManager.uIManager;
    }

    public void InitialiseStamina(float maxStaminaAmount, float staminaRegenRateAmount, float staminaRegenWaitTimeAmount)
    {
        maxStamina = maxStaminaAmount;
        stamina = maxStamina;
        staminaRegenerationRate = staminaRegenRateAmount;
        staminaRegenWaitTime = staminaRegenWaitTimeAmount;
    }
    #endregion

    #region TakeStamina function 
    public void TakeStamina(float staminaTaken)
    {
        stamina -= staminaTaken;
        stamina = Mathf.Clamp(stamina, 0f, maxStamina);
        uIManager.UpdateStaminaBar(stamina, maxStamina);
    }
    #endregion

    #region Stamina Regen 
    public void StartStaminaRegeneration()
    {
        if (!staminaRegenerating)
        { 
            staminaRegenerating = true; 
            StartCoroutine(WaitForStaminaRegeneration()); 
        }
    }
    private IEnumerator WaitForStaminaRegeneration()
    {
        if (!staminaRegenerating) yield break;
        yield return new WaitForSeconds(staminaRegenWaitTime);
        if (!staminaRegenerating) yield break;
        StartCoroutine(RegenerateStamina());
    }
    private IEnumerator RegenerateStamina()
    {
        if (!staminaRegenerating) yield break;
        if (stamina >= maxStamina){ staminaRegenerating = false; yield break; }
        stamina += staminaRegenerationRate;
        stamina = Mathf.Clamp(stamina, 0f, maxStamina);
        uIManager.UpdateStaminaBar(stamina, maxStamina);
        yield return new WaitForSeconds(0.5f);
        if (!staminaRegenerating) yield break;
        StartCoroutine(RegenerateStamina());
    }
    public void StopStaminaRegeneration()
    {
        staminaRegenerating = false;
    }
    #endregion
}
