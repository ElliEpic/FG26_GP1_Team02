using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameMenus : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject winMenu;
    [SerializeField] private TextMeshProUGUI winnerText;

    [SerializeField] private string mainMenuSceneName = "MainMenu";
    // ASSIGNMENT 6: Keep manual pause and disconnect pause separate.
    private bool waitingForController;
    private bool paused = false;
    private bool gameOver = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseMenu.SetActive(false);
        winMenu.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        // TODO 6A: Check only the required player indices from the session.
        // Use PlayerInput device-loss/regained notifications OR inspect paired
        // device availability each frame. Test the actual Adaptive Controllers.
        // If a required device is lost, set waitingForController and pause.
        // On regain, verify the original player pairing, then clear the flag.
        // Resume only if not manually paused and not gameOver.
        // Never pause for the unused P2 device in single-player.
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && !paused && !gameOver)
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

        PlayerInput player1 = PlayerInput.GetPlayerByIndex(0);
        PlayerInput player2 = PlayerInput.GetPlayerByIndex(1);

        if (player1 != null && winningPlayer == player1.gameObject)
        {
            winnerText.text = "Player 1 Wins!";
        }
        else if (player2 != null && winningPlayer == player2.gameObject)
        {
            winnerText.text = "Player 2 Wins!";
        }

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        if (waitingForController || gameOver)
        {
            return;
        }
        // TODO 6B: Show a reconnect message and keep UI usable at timeScale 0.
        // A reconnect must not accidentally clear an existing manual pause.
        paused = false;
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        // TODO 6C: Refuse restart while required devices are missing.
        // Preserve the session assignments; the new scene starts a new countdown.
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void ReturnToMain()
    {
        Time.timeScale = 1f;
        // TODO 7B: Call the persistent manager's ResetAssignments method.
        // Ensure input assignment starts again in the menu, not during unloading.
        UnityEngine.SceneManagement.SceneManager.LoadScene(mainMenuSceneName);
    }
}
