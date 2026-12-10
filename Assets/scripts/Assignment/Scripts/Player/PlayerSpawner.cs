using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField, Range(1, 2)] private int maxPlayers = 2;

    [Header("Split Screen")]
    [SerializeField] private SplitScreenManager splitScreenManager;
    
    // ASSIGNMENT 3: Old JoinPlayer1/JoinPlayer2 listeners removed because
    // menu input must not spawn players. The inputActions Inspector field is
    // retained for now to avoid unnecessarily changing serialized settings.
    [SerializeField] private RaceCountdownManager countdown;

    private void Start()
    {
        // TODO 3A: Get ControllerAssignmentManager.Instance; if null, log and return.
        // TODO 3B: Validate count, devices, prefab, spawn points and camera reference
        // BEFORE spawning either player. Check both device.added and distinct IDs.
        // TODO 3C: Call SpawnPlayer with P1 device and index 0.
        // TODO 3D: Only for count == 2, call SpawnPlayer with P2 device and index 1.
        // maxPlayers must permit the chosen count. Check that each spawn succeeded.
        // TODO 4E: After both required players exist and are locked, call countdown.BeginCountdown().
        Debug.Log("TODO: Spawn the selected players from the session.");
    }

    private void SpawnPlayer(InputDevice device, int playerIndex)
    {
        // TODO 3E: Also reject null/disconnected devices and invalid spawn indices.
        // For assignment 4, lock each created player before its first physics step.
        if (PlayerInput.all.Count >= maxPlayers)
        {
            return;
        }

        if (PlayerInput.GetPlayerByIndex(playerIndex) != null)
        {
            return;
        }

        if (PlayerInput.FindFirstPairedToDevice(device) != null)
        {
            return;
        }

        PlayerInput player = PlayerInput.Instantiate(playerPrefab, playerIndex: playerIndex, pairWithDevice: device);

        // TODO 3F: Ensure automatic control scheme switching cannot steal a device.
        // Verify the actual paired devices in the Input Debugger, including keyboard.
        Rigidbody body = player.GetComponent<Rigidbody>();
        body.position = spawnPoints[playerIndex].position;
        player.gameObject.name = $"Player {playerIndex + 1}";
        splitScreenManager.SetPlayer(player.transform, playerIndex);
        // TODO 4D: Call player.GetComponent<PlayerMovement>().SetRaceLocked(true).
        // Do this before the first FixedUpdate. Keep the camera call unchanged.
        // Hint: change SpawnPlayer to return PlayerInput (or null on failure)
        // if you need to confirm both spawns succeeded before starting the timer.
    }
}
