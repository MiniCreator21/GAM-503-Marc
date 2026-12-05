using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Slider staminaBar;
    [SerializeField] private float messageShowTime = 8f;
    [SerializeField] private GameObject youWinMsg;
    [SerializeField] private GameObject youLoseMsg;

    void Start()
    {
        InitialiseMessages();
    }
    private void InitialiseMessages()
    {
        youWinMsg.SetActive(false);
        youLoseMsg.SetActive(false);
    }

    public void UpdateStaminaBar(float stamina, float maxStamina)
    {
        staminaBar.value = Mathf.InverseLerp(0, maxStamina, stamina);
    }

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
    public void ToMainMenu()
    {
        SceneManager.LoadScene(0);
    }
}
