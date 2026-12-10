using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField, Range(1, 2)] private int maxPlayers = 2;
    
    [SerializeField] private Material player1Material;
    [SerializeField] private Material player2Material;
    
    [Header("Split Screen")]
    [SerializeField] private SplitScreenManager splitScreenManager;
    
    private InputAction joinPlayer1;
    private InputAction joinPlayer2;

    private void Awake()
    {
        joinPlayer1 = inputActions.FindAction("UI/JoinPlayer1", true).Clone();
        joinPlayer2 = inputActions.FindAction("UI/JoinPlayer2", true).Clone();
    }

    private void OnEnable()
    {
        joinPlayer1.performed += JoinPlayer1;
        joinPlayer2.performed += JoinPlayer2;

        joinPlayer1.Enable();
        joinPlayer2.Enable();
    }

    private void OnDisable()
    {
        joinPlayer1.performed -= JoinPlayer1;
        joinPlayer2.performed -= JoinPlayer2;

        joinPlayer1.Disable();
        joinPlayer2.Disable();
    }

    private void OnDestroy()
    {
        joinPlayer1.Dispose();
        joinPlayer2.Dispose();
    }

    private void JoinPlayer1(InputAction.CallbackContext context)
    {
        
        SpawnPlayer(context.control.device, 0);
    }

    private void JoinPlayer2(InputAction.CallbackContext context)
    {
        if (maxPlayers == 2)
        {
            SpawnPlayer(context.control.device, 1);
        }
    }

    private void SpawnPlayer(InputDevice device, int playerIndex)
    {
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

        Material material = playerIndex == 0 ? player1Material : player2Material;

        player.GetComponent<Renderer>().sharedMaterial = material;
        player.transform.Find("Head").GetComponent<Renderer>().sharedMaterial = material;
        player.transform.Find("L_Wing").GetComponent<Renderer>().sharedMaterial = material;
        player.transform.Find("R_Wing").GetComponent<Renderer>().sharedMaterial = material;
        player.transform.Find("L_Wing/BendPoint/L_WingBend").GetComponent<Renderer>().sharedMaterial = material;
        
        Rigidbody body = player.GetComponent<Rigidbody>();
        body.position = spawnPoints[playerIndex].position;
        player.gameObject.name = $"Player {playerIndex + 1}";
        splitScreenManager.SetPlayer(player.transform, playerIndex);
    }
}
