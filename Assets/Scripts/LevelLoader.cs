using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    void Start()
    {
        GameData.GameWon = false;
        GameData.Level = 1;
        LoadLevel();
    }

    public void LoadLevel()
    {
        if (GameData.Level > 1) SceneManager.UnloadSceneAsync($"Level{GameData.Level - 1}");
        GameData.GameWon = false;
        SceneManager.LoadScene($"Level{GameData.Level}", LoadSceneMode.Additive);
    }
}
