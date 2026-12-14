using UnityEngine;
using UnityEngine.SceneManagement;

public class WinMenu : MonoBehaviour
{
    
    private LevelChunkSpawner level;

    void Start()
    {
        level = FindAnyObjectByType<LevelChunkSpawner>();
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");

    }
}
