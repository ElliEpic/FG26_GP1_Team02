using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

// ASSIGNMENT 1: Remember devices, not player GameObjects.
// Attach to an empty root GameObject in MainMenu_addon_test.
public class ControllerAssignmentManager : MonoBehaviour
{
    public static ControllerAssignmentManager Instance { get; private set; }
    public InputDevice Player1Device { get; private set; }
    public InputDevice Player2Device { get; private set; }
    public int SelectedPlayerCount { get; private set; } = 1;

    private bool acceptingAssignments = true;
    private IDisposable buttonListener; // IDisposable is a built-in C# interface used for cleaning up resources that are no longer needed.

    private void Awake()
    {
        // This is the same persistence pattern as your AudioManager.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        if (Instance == this)
        {
            buttonListener = InputSystem.onAnyButtonPress.Call(OnButtonPressed);
            Debug.Log("button listener is active");
        }
    }

    private void OnDisable()
    {
        buttonListener?.Dispose(); // Stop listening when disabled.
        buttonListener = null;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void OnButtonPressed(InputControl control)
    {
        if (!acceptingAssignments)
        {
            Debug.Log("Not accepting assignments.");
            return;
        }

        InputDevice device = control.device;
        if (!(device is Gamepad) && !(device is Keyboard))
        {
            Debug.Log("Pressed mouse.");
            return;
        }

        if (device == Player1Device || device == Player2Device)
        {
            return;
        }

        if (Player1Device == null)
        {
            Player1Device = device;
        }

        else if (Player2Device == null)
        {
            Player2Device = device;
        }

        Debug.Log(device.displayName + " | ID: " + device.deviceId + " | " + control.name);


        // TODO 1A: If this device equals either stored device, return.
        // TODO 1B: If Player1Device is null, assign device to it.
        // TODO 1C: Otherwise, if Player2Device is null, assign device to it.
        // For the keyboard exercise, only count keys bound to UI actions;
        // similarly, consider filtering gamepad inputs to A, B and D-pad.
        // Hint: an if / else if chain fills only one slot per press.
        // Test: two identical controllers have different deviceId values.
    }

    public bool TryPrepareGame(int playerCount)
    {
        if (playerCount != 1 && playerCount != 2)
        {
            return false; 
        }

        if (Player1Device == null || !Player1Device.added)
        {
            Debug.Log("Cannot start: P1 device missing / disconnected.");
            return false;
        }

        if (Player2Device == null && playerCount == 2) 
        {
            foreach (Gamepad gamepad in Gamepad.all)
            {
                if (gamepad == Player1Device)
                {
                   continue;
                }

                Player2Device = gamepad;
                break;
            }
        }

        if (playerCount == 2)
        {
            if(Player2Device == null || !Player2Device.added)
            {
                Debug.Log($"Cannot start: P2 device missing or disconnected. Unity detects {Gamepad.all.Count} gamepads.");
                return false; 
            }

            if (Player2Device == Player1Device)
            {
                Debug.Log("Cannot start: P1 and P2 have the same device.");
                return false; 
            }
        }

        SelectedPlayerCount = playerCount;

        acceptingAssignments = false; 
        
        Debug.Log(SelectedPlayerCount + " players!");

        return true; 
        
        // TODO 2A: Reject counts other than 1 or 2.
        // TODO 2B: Check Player1Device != null and Player1Device.added.
        // TODO 2C: For two players, if P2 is null, foreach over Gamepad.all.
        // Skip P1; assign the first available compatible gamepad to P2.
        // If P2 was already assigned but disconnected, wait for that device.
        // TODO 2D: Validate P2 for two-player mode (connected, distinct).
        // TODO 2E: Only on success, store playerCount, set acceptingAssignments
        // false and return true. For failure return false and keep listening.
        //Debug.Log("TODO: Finish TryPrepareGame before loading the race.");
        //return false; // Safe starter: do not load an unprepared race.
    }
    
    public void ResetAssignments()
    {
        
        Player1Device = null;
        Player2Device = null;   
        SelectedPlayerCount = 1;

        acceptingAssignments = true;

        Debug.Log("Controller assignments have been reset.");
    }
    
        // TODO 7A: Clear both device references, reset count and allow assignments.
        // Only call on return from gameplay, NOT when changing menu panels
}
