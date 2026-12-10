using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class GameMenus : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject winMenu;
    [SerializeField] private TextMeshProUGUI winnerText;
    
    [SerializeField] private InputActionAsset inputActions;
    private InputAction pauseAction;
    
    [SerializeField] private GameObject winMenuFirstButton;
    
    [SerializeField] string mainMenuScene = "MainMenu";
    
    private bool paused = false;
    private bool gameOver = false;

    void Awake()
    {
        pauseAction = inputActions.FindAction("UI_test/Pause", true).Clone();
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseMenu.SetActive(false);
        winMenu.SetActive(false);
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
            Time.timeScale = 0f;
        }
    }

    public void GameOver(GameObject winningPlayer)
    {
        gameOver = true;
        winMenu.SetActive(true);
        pauseMenu.SetActive(false);

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(winMenuFirstButton);

        PlayerInput player1 = PlayerInput.GetPlayerByIndex(0);
        PlayerInput player2 = PlayerInput.GetPlayerByIndex(1);

        if (winningPlayer == player1.gameObject)
        {
            winnerText.text = "Spelare 1 har vunnit!";
        }
        else if (winningPlayer == player2.gameObject)
        {
            winnerText.text = "Spelare 2 har vunnit!";
        }

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        paused = false;
        pauseMenu.SetActive(false);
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
