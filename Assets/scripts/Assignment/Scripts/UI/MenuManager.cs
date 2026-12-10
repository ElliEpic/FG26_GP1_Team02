using NUnit.Framework;
using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class MenuManager : MonoBehaviour
{
    [SerializeField] string sceneName;
    [SerializeField] Canvas mainMenu;
    [SerializeField] TMP_Dropdown resolutionDropDown;
    [Header("Play mode - Assignment 2")]
    [SerializeField] private GameObject playModePanel;
    [SerializeField] private GameObject firstPlayModeButton;
    [SerializeField] private GameObject firstMainMenuButton;
    private List<Resolution> resolutions = new List<Resolution>();

    void Start()
    {
        ResolutionDropDown();
        resolutionDropDown.onValueChanged.AddListener(SetResolution);
    }
    
    void ResolutionDropDown()
    {
        resolutions.Clear();
        List<string> options = new List<string>();

        foreach (Resolution res in Screen.resolutions) 
        {
            if (resolutions.Exists(r => r.width == res.width && r.height == res.height)) continue;

            resolutions.Add(res);
            options.Add(res.width + " x " + res.height);
        }

        resolutionDropDown.ClearOptions();
        resolutionDropDown.AddOptions(options);
    }

    public void SetResolution(int index)
    {
        Resolution res = resolutions[index];
        Screen.SetResolution(res.width, res.height, Screen.fullScreen);
        resolutionDropDown.value = index;

        PlayerPrefs.SetInt("resolution", index);
    }

    public void StartGame()
    {
        // The Play button should open a panel, not load the game yet.
        if (playModePanel == null)
        {
            Debug.Log("Assign the Playmode_selection panel in the Inspector.");
            return;
        }
        mainMenu.enabled = false;
        playModePanel.SetActive(true);
        // TODO 2F: Select firstPlayModeButton using EventSystem.current.
        // Check the panel is not under a disabled Canvas.

    }

    public void ChooseOnePlayer()
    {
        ChooseMode(1);
    }

    public void ChooseTwoPlayers()
    {
        ChooseMode(2);
    }

    private void ChooseMode(int playerCount)
    {
        // TODO 2G: Get ControllerAssignmentManager.Instance and check for null.
        // TODO 2H: Call TryPrepareGame(playerCount). Only if it returns true,
        // load sceneName using the original SceneManager.LoadScene call.
        // If false, show a message and stay here. Retrying is OK at first;
        // later implement a waiting panel that can retry when a device connects.
        Debug.Log("Selected mode: " + playerCount);
    }

    public void BackFromPlayMode()
    {
        // TODO 2I: Hide playModePanel, show mainMenu, select firstMainMenuButton.
        // Do not reset device assignments here.
    }

    public void Settings()
    {
        mainMenu.enabled = false;

        int resolutionIndex = PlayerPrefs.GetInt("resolution");

        SetResolution(resolutionIndex);
    }

    public void Back()
    {
        mainMenu.enabled = true;
    }

    public void Quit()
    {
        Application.Quit();
    }
}
