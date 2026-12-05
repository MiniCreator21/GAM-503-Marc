using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    #region Variables 
    [SerializeField] private int noOfLevels = 4;
    private PlayerManager player;
    [SerializeField] private TrailManager trailManager;
    [SerializeField] private UIManager uIManager;
    #endregion

    #region Start 
    void Start()
    {
        GameData.GameWon = false;
        GameData.Level = 1;
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerManager>();
        LoadLevel();
    }
    #endregion

    #region Level Loading 
    public void LoadLevel()
    {
        //Debug.Log($"Scene to load: Level{GameData.Level}");
        if (GameData.Level > 1) SceneManager.UnloadSceneAsync($"Level{GameData.Level - 1}");
        GameData.GameWon = false;
        SceneManager.LoadScene($"Level{GameData.Level}", LoadSceneMode.Additive);
    }
    public void NextLevel()
    {
        if (GameData.Level < noOfLevels)
        {
            GameData.Level += 1;
            player.Initialise();
            trailManager.Initialise();
            uIManager.Initialise();
            LoadLevel();
        }
    }
    #endregion
}
