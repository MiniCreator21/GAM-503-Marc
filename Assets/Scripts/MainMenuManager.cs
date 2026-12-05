using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class MainMenuManager : MonoBehaviour
{
    #region Dependencies 
    public GameObject MainMenuPanel;
    public GameObject LevelSelectPanel;
    public GameObject OptionsMenuPanel;
    private List<GameObject> menuPanelStack;
    #endregion

    #region Awake 
    void Awake()
    {
        menuPanelStack = new List<GameObject>(); //stack to hold previous menu panels (to be able to go back) 
        LevelSelectPanel.SetActive(false);
        OptionsMenuPanel.SetActive(false);
        MainMenuPanel.SetActive(true); //starts on main menu 
        MainMenu(); //calls main menu panel 
    }
    #endregion

    #region Public functions 
    public void MainMenu() //public method called by the appropriate button when clicked 
    {
        menuPanelStack.Add(MainMenuPanel); //adds menu to menu panel stack (push function) 
        ShowPanel(); //shows the top panel in the stack (just added) 
    }
    public void LevelSelect()
    {
        menuPanelStack.Add(LevelSelectPanel);
        ShowPanel();
    }
    public void OptionsMenu()
    {
        menuPanelStack.Add(OptionsMenuPanel);
        ShowPanel();
    }
    public void Back() //function all back buttons call 
    {
        menuPanelStack[menuPanelStack.Count - 1].SetActive(false); //makes top panel in stack inactive 
        menuPanelStack.RemoveAt(menuPanelStack.Count - 1); //removes top panel from stack (pop function) 
        ShowPanel(); //shows new top panel in stack (previous menu panel) 
    }
    private void ShowPanel()
    {
        if (menuPanelStack.Count > 1) menuPanelStack[menuPanelStack.Count - 2].SetActive(false); //makes last panel inactive (if there was one) 
        menuPanelStack[menuPanelStack.Count - 1].SetActive(true); //makes top panel in stack active 
    }
    public void LoadLevel(int levelNo)
    {
        GameData.Level = levelNo;
        SceneManager.LoadScene(1);
    }
    public void QuitGame() //called by quit game button 
    {
        Application.Quit(); //exits the application 
    }
    #endregion
}
