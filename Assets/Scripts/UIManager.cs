using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    #region Dependencies 
    [SerializeField] private Slider staminaBar;
    [SerializeField] private float messageShowTime = 8f;
    [SerializeField] private GameObject youWinMsg;
    [SerializeField] private GameObject youLoseMsg;
    #endregion

    #region Start 
    void Start()
    {
        Initialise();
    }
    
    public void Initialise()
    {
        InitialiseMessages();
    }
    private void InitialiseMessages()
    {
        youWinMsg.SetActive(false);
        youLoseMsg.SetActive(false);
    }
    #endregion

    #region Stamina Bar 
    public void UpdateStaminaBar(float stamina, float maxStamina)
    {
        staminaBar.value = Mathf.InverseLerp(0, maxStamina, stamina);
    }
    #endregion

    #region Win/Lose Messages 
    private IEnumerator WaitMessageTimer(GameObject message)
    {
        yield return new WaitForSeconds(messageShowTime);
        message.SetActive(false);
    }
    public void ShowLose()
    {
        youLoseMsg.SetActive(true);
    }
    public void ShowWin()
    {
        youWinMsg.SetActive(true);
    }
    #endregion

    #region ToMainMenu 
    public void ToMainMenu()
    {
        SceneManager.LoadScene(0);
    }
    #endregion
}
