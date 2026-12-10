using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// ASSIGNMENT 4: Attach to an empty GameObject in Ellies.
// PlayerSpawner should start this only after every required player is ready.
public class RaceCountdownManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countdownText;
    [SerializeField, Min(1)] private int countdownSeconds = 5;
    private bool started;

    public void BeginCountdown()
    {
        if (started)
        {
            return;
        }
        started = true;
        StartCoroutine(Countdown());
    }

    private IEnumerator Countdown()
    {
        // TODO 4F: Validate text reference and required spawned players first.
        // Players must already be completely locked by PlayerSpawner.
        for (int seconds = countdownSeconds; seconds > 0; seconds--)
        {
            if (countdownText != null)
            {
                countdownText.text = seconds.ToString();
            }

            // A scaled wait stops when GameMenus sets Time.timeScale to zero.
            yield return new WaitForSeconds(1f);
        }

        // TODO 4G: Only when all required devices are available and the game
        // is not paused, release every spawned player in the same frame.
        // Hint: foreach (PlayerInput player in PlayerInput.all) ...
        // Call SetRaceLocked(false) on each player's PlayerMovement.
        // Show GO!, start race timing if applicable, and hide text after a delay.
        // Starter deliberately does not release players or claim the race started.
        Debug.Log("TODO: Release players together and display GO!");
    }
}
