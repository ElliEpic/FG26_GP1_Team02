using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform[] spawnPoints;
    
    [SerializeField] private Material player1Material;
    [SerializeField] private Material player2Material;
    
    [Header("Split Screen")]
    [SerializeField] private SplitScreenManager splitScreenManager;
    
    private void Start()
    {
        var controllerManager = ControllerAssignmentManager.Instance;
        if (controllerManager == null)
        {
            return;
        }

        SpawnPlayer(controllerManager.Player1Device, 0);

        if (controllerManager.SelectedPlayerCount == 2)
        {
            SpawnPlayer(controllerManager.Player2Device, 1);
        }
    }

    private void SpawnPlayer(InputDevice device, int playerIndex)
    {
        if (device == null || !device.added)
        {
            return;
        }

        if (PlayerInput.all.Count >= ControllerAssignmentManager.Instance.SelectedPlayerCount)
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
