using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.Video;
using UnityEngine.UI;

public class GameMenus : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject pauseSettings;
    [SerializeField] private GameObject winMenu;
    [SerializeField] private TextMeshProUGUI winnerText;
    [SerializeField] private Image winnerImage;
    [SerializeField] Sprite WinnerSprite1;
    [SerializeField] Sprite WinnerSprite2;
    
    [SerializeField] private InputActionAsset inputActions;
    private InputAction pauseAction;
    
    [SerializeField] private GameObject winMenuFirstButton;
    [SerializeField] private GameObject settingsMenuFirstButton;

    [SerializeField] private GameObject pauseMenuButton;

    [SerializeField] private GameObject progressBarGroup;

    [SerializeField] string mainMenuScene = "MainMenu";
    
    [SerializeField] private GameObject winCutscene;
    
    private bool paused = false;
    private bool gameOver = false;

    void Awake()
    {
        pauseAction = inputActions.FindAction("UI_test/Pause", true).Clone();
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        QualitySettings.SetQualityLevel(PlayerPrefs.GetInt("quality", QualitySettings.GetQualityLevel()), true);

        pauseMenu.SetActive(false);
        winMenu.SetActive(false);
        pauseSettings.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (!pauseAction.WasPressedThisFrame() || gameOver)
        {
            return;
        }
        if (paused)
        {
            ResumeGame();
        }
        else
        {
            paused = true;
            pauseMenu.SetActive(true);
            progressBarGroup.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void EnableSettings()
    {
        progressBarGroup.SetActive(false);
        pauseMenu.SetActive(false);
        pauseSettings.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(settingsMenuFirstButton);
    }

    public void DisableSettings() 
    {
        PlayerPrefs.SetInt("quality", QualitySettings.GetQualityLevel());
        PlayerPrefs.Save();
        progressBarGroup.SetActive(true);
        pauseSettings.SetActive(false);
        pauseMenu.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(pauseMenuButton);
    }

    public void GameOver(GameObject winningPlayer)
    {
        gameOver = true;
        pauseMenu.SetActive(false);
        progressBarGroup.SetActive(false);
        
        GameObject cutscene = Instantiate(winCutscene, transform.position, transform.rotation);
        cutscene.GetComponentInChildren<VideoPlayer>().loopPointReached += EndReached;
        
        PlayerInput player1 = PlayerInput.GetPlayerByIndex(0);
        PlayerInput player2 = PlayerInput.GetPlayerByIndex(1);

        if (winningPlayer == player1.gameObject)
        {
            winnerText.text = "Spelare 1 har vunnit!";
            winnerImage.sprite = WinnerSprite1;
        }
        else if (winningPlayer == player2.gameObject)
        {
            winnerText.text = "Spelare 2 har vunnit!";
            winnerImage.sprite = WinnerSprite2;
        }

        Time.timeScale = 0f;
    }

    void EndReached(VideoPlayer vp)
    {
        winMenu.SetActive(true);
        
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(winMenuFirstButton);
    }

    public void ResumeGame()
    {
        paused = false;
        pauseMenu.SetActive(false);
        pauseSettings.SetActive(false);
        EventSystem.current.SetSelectedGameObject(pauseMenuButton);
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void ReturnToMain()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(mainMenuScene);
    }
    
    void OnEnable()
    {
        pauseAction.Enable();
    }

    void OnDisable()
    {
        pauseAction.Disable();
    }
    
    void OnDestroy()
    {
        pauseAction?.Dispose();
    }
}
