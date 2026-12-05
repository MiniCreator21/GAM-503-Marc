using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    #region Start 
    void Start()
    {
        GameData.GameWon = false;
        GameData.Level = 1;
        LoadLevel();
    }
    #endregion

    #region Level Loading 
    public void LoadLevel()
    {
        if (GameData.Level > 1) SceneManager.UnloadSceneAsync($"Level{GameData.Level - 1}");
        GameData.GameWon = false;
        SceneManager.LoadScene($"Level{GameData.Level}", LoadSceneMode.Additive);
    }
    #endregion
}
